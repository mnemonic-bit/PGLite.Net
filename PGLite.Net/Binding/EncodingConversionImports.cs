using System.Buffers;
using System.Text;
using Wasmtime;

namespace PGLiteNet.Binding;

internal sealed class EncodingConversionImports(
    Memory memory, Func<string, ValueBox[], int> invokeInt, Action<string, ValueBox[]> invokeVoid)
{
    private const int Utf8 = 6, PostgresError = 21;
    private static readonly string[] EncodingNames =
    [
        "SQL_ASCII", "EUC_JP", "EUC_CN", "EUC_KR", "EUC_TW", "EUC_JIS_2004", "UTF8", "MULE_INTERNAL",
        "LATIN1", "LATIN2", "LATIN3", "LATIN4", "LATIN5", "LATIN6", "LATIN7", "LATIN8", "LATIN9", "LATIN10",
        "WIN1256", "WIN1258", "WIN866", "WIN874", "KOI8R", "WIN1251", "WIN1252", "ISO_8859_5", "ISO_8859_6",
        "ISO_8859_7", "ISO_8859_8", "WIN1250", "WIN1253", "WIN1254", "WIN1255", "WIN1257", "KOI8U",
        "SJIS", "BIG5", "GBK", "UHC", "GB18030", "JOHAB", "SHIFT_JIS_2004",
    ];

    public bool Supports(string name) => name is "check_encoding_conversion_args" or "pg_utf8_islegal"
        or "report_invalid_encoding" or "report_untranslatable_char";

    public void Dispatch(string name, ReadOnlySpan<ValueBox> args, Span<ValueBox> results)
    {
        var first = args[0].AsInt32();
        var second = args[1].AsInt32();
        switch (name)
        {
            case "check_encoding_conversion_args":
                CheckArguments(first, second, args[2].AsInt32(), args[3].AsInt32(), args[4].AsInt32());
                return;
            case "pg_utf8_islegal":
                results[0] = second is >= 1 and <= 4 &&
                    Rune.DecodeFromUtf8(memory.GetSpan(first, second), out _, out var consumed) == OperationStatus.Done &&
                    consumed == second ? 1 : 0;
                return;
            case "report_invalid_encoding":
                ReportError("22021",
                    $"invalid byte sequence for encoding \"{EncodingName(first)}\": {CharacterBytes(first, second, args[2].AsInt32())}");
                return;
            case "report_untranslatable_char":
                var bytes = CharacterBytes(first, args[2].AsInt32(), args[3].AsInt32());
                ReportError("22P05",
                    $"character with byte sequence {bytes} in encoding \"{EncodingName(first)}\" has no equivalent in encoding \"{EncodingName(second)}\"");
                return;
            default:
                throw new NotSupportedException($"Unknown encoding conversion import: {name}.");
        }
    }

    private void CheckArguments(int source, int target, int length, int expectedSource, int expectedTarget)
    {
        if ((uint)source >= EncodingNames.Length)
            ReportError("XX000", $"invalid source encoding ID: {source}");
        if ((uint)target >= EncodingNames.Length)
            ReportError("XX000", $"invalid destination encoding ID: {target}");
        if (expectedSource >= 0 && source != expectedSource)
            ReportError("XX000", $"expected source encoding \"{EncodingName(expectedSource)}\", but got \"{EncodingName(source)}\"");
        if (expectedTarget >= 0 && target != expectedTarget)
            ReportError("XX000", $"expected destination encoding \"{EncodingName(expectedTarget)}\", but got \"{EncodingName(target)}\"");
        if (length < 0)
            ReportError("XX000", "encoding conversion length must not be negative");
    }

    private static string EncodingName(int id) => (uint)id < EncodingNames.Length ? EncodingNames[id] : id.ToString();

    private string CharacterBytes(int encoding, int pointer, int remaining)
    {
        if (remaining <= 0) return "";
        var length = encoding == Utf8 ? invokeInt("pg_utf_mblen_private", [pointer]) : 1;
        return string.Join(' ', memory.GetSpan(pointer, Math.Min(length, remaining)).ToArray().Select(b => $"0x{b:x2}"));
    }

    private void ReportError(string sqlState, string message)
    {
        var stack = invokeInt("emscripten_stack_get_current", []);
        try
        {
            var format = WriteStackString("%s");
            var text = WriteStackString(message);
            var arguments = invokeInt("_emscripten_stack_alloc", [sizeof(int)]);
            memory.WriteInt32(arguments, text);
            var code = 0;
            for (var i = 0; i < sqlState.Length; i++)
                code |= ((sqlState[i] - '0') & 63) << (6 * i);

            if (invokeInt("errstart_cold", [PostgresError, 0]) != 0)
            {
                _ = invokeInt("errcode", [code]);
                _ = invokeInt("errmsg_internal", [format, arguments]);
                invokeVoid("errfinish", [0, 0, 0]);
            }
            throw new InvalidOperationException(message);
        }
        finally
        {
            invokeVoid("_emscripten_stack_restore", [stack]);
        }
    }

    private int WriteStackString(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value + '\0');
        var pointer = invokeInt("_emscripten_stack_alloc", [bytes.Length]);
        bytes.CopyTo(memory.GetSpan(pointer, bytes.Length));
        return pointer;
    }
}
