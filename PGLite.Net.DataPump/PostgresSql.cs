using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace PGLiteNet.DataPump;

internal static partial class PostgresSql
{
    public static string Identifier(string name)
    {
        if (name.Length == 0 || name.Contains('\0') || Encoding.UTF8.GetByteCount(name) > 63)
            throw new NotSupportedException($"'{name}' is not a valid PostgreSQL identifier (1–63 UTF-8 bytes).");
        return QuoteIdentifier(name);
    }

    public static string QuoteIdentifier(string name) => "\"" + name.Replace("\"", "\"\"") + "\"";

    public static string Table(string name) => "public." + Identifier(name);

    public static string Literal(string value)
    {
        if (value.Contains('\0'))
            throw new NotSupportedException("PostgreSQL text cannot contain a NUL character.");
        return "E'" + value.Replace("\\", "\\\\").Replace("'", "''") + "'";
    }

    public static string TargetType(string declaredType)
    {
        var type = declaredType.Trim().ToUpperInvariant();
        return type switch
        {
            "BOOL" or "BOOLEAN" => "boolean",
            "DATE" or "DATETIME" or "TIME" or "TIMESTAMP" => "text",
            _ when type.Contains("INT") => "bigint",
            _ when type.Contains("CHAR") || type.Contains("CLOB") || type.Contains("TEXT") => "text",
            _ when type.Length == 0 || type.Contains("BLOB") => "bytea",
            _ when type.Contains("REAL") || type.Contains("FLOA") || type.Contains("DOUB") => "double precision",
            _ => "numeric"
        };
    }

    public static string Value(object value, string targetType) => (value, targetType) switch
    {
        (DBNull, _) => "NULL",
        (byte[] bytes, "bytea") => Binary(Convert.ToHexString(bytes)),
        (string text, "text") => Literal(text),
        (long number, "boolean") when number is 0 or 1 => number == 1 ? "TRUE" : "FALSE",
        (double number, "boolean") when number is 0 or 1 => number == 1 ? "TRUE" : "FALSE",
        (string text, "boolean") when text.Equals("TRUE", StringComparison.OrdinalIgnoreCase) => "TRUE",
        (string text, "boolean") when text.Equals("FALSE", StringComparison.OrdinalIgnoreCase) => "FALSE",
        (long number, "text" or "bigint" or "double precision" or "numeric") =>
            Literal(number.ToString(CultureInfo.InvariantCulture)),
        (double number, "text" or "double precision" or "numeric") =>
            Literal(number.ToString("R", CultureInfo.InvariantCulture)),
        _ => throw new NotSupportedException($"Cannot convert a SQLite {value.GetType().Name} value to PostgreSQL {targetType}.")
    };

    public static string Default(string expression, string targetType, SqliteTransaction source)
    {
        var term = expression.Trim();
        while (term.Length >= 2 && term[0] == '(' && term[^1] == ')')
            term = term[1..^1].Trim();

        if (term.Equals("NULL", StringComparison.OrdinalIgnoreCase))
            return "NULL";
        if (StringDefault().IsMatch(term))
        {
            var value = term[1..^1].Replace("''", "'");
            if (targetType == "text")
                return Literal(value);
            if (NumberDefault().IsMatch(value))
                return NumericDefault(value, targetType, source, quoted: true);
            if (targetType == "boolean" && BooleanDefault(value) is { } boolean)
                return boolean;
        }
        if (targetType == "bytea" && BlobDefault().IsMatch(term))
            return Binary(term[2..^1]);
        if (NumberDefault().IsMatch(term))
            return NumericDefault(term, targetType, source);

        if (BooleanDefault(term) is { } keyword)
            return Value(keyword == "TRUE" ? 1L : 0L, targetType);
        if (targetType == "text")
        {
            var format = term.ToUpperInvariant() switch
            {
                "CURRENT_DATE" => "YYYY-MM-DD",
                "CURRENT_TIME" => "HH24:MI:SS",
                "CURRENT_TIMESTAMP" => "YYYY-MM-DD HH24:MI:SS",
                _ => null
            };
            if (format is not null)
                return $"pg_catalog.to_char(pg_catalog.statement_timestamp() AT TIME ZONE 'UTC', '{format}')";
        }
        throw new NotSupportedException($"Unsupported SQLite default for PostgreSQL {targetType}: {expression}");
    }

    private static string NumericDefault(string term, string targetType, SqliteTransaction source, bool quoted = false)
    {
        if (long.TryParse(term, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var integer)
            && targetType != "bytea")
            return Value(integer, targetType);

        var sql = targetType == "text" ? "SELECT CAST(CAST($name AS REAL) AS TEXT)"
            : quoted ? "SELECT CAST($name AS NUMERIC)" : "SELECT CAST($name AS REAL)";
        using var command = SqliteTable.Command(source, sql, term);
        var value = command.ExecuteScalar()!;
        if (targetType is "bigint" or "boolean" or "numeric" && value is double real &&
            double.IsInteger(real) && real > long.MinValue && real < (double)long.MaxValue)
            value = (long)real;
        return Value(value, targetType);
    }

    private static string? BooleanDefault(string term) => term.ToUpperInvariant() switch
    {
        "TRUE" => "TRUE",
        "FALSE" => "FALSE",
        _ => null
    };

    private static string Binary(string hex) => $"pg_catalog.decode('{hex}', 'hex')";

    [GeneratedRegex(@"\A'(?:[^']|'')*'\z")]
    private static partial Regex StringDefault();

    [GeneratedRegex(@"\A[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?\z")]
    private static partial Regex NumberDefault();

    [GeneratedRegex(@"\A[xX]'(?:[0-9A-Fa-f]{2})*'\z")]
    private static partial Regex BlobDefault();
}
