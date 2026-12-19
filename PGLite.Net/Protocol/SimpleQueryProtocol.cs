using System.Buffers.Binary;
using System.Text;

namespace PGLiteNet.Protocol;

internal static class SimpleQueryProtocol
{
    public static byte[] Encode(string sql)
    {
        ArgumentNullException.ThrowIfNull(sql);
        if (sql.Contains('\0')) throw new ArgumentException("SQL cannot contain a NUL character.", nameof(sql));

        var length = checked(sizeof(int) + Encoding.UTF8.GetByteCount(sql) + 1);
        var frame = new byte[checked(1 + length)];
        frame[0] = (byte)'Q';
        BinaryPrimitives.WriteInt32BigEndian(frame.AsSpan(1), length);
        Encoding.UTF8.GetBytes(sql, frame.AsSpan(5));
        return frame;
    }

    public static QueryResult Parse(ReadOnlySpan<byte> response)
    {
        IReadOnlyList<QueryField> fields = [];
        var rows = new List<string?[]>();
        IReadOnlyList<QueryField> finalFields = [];
        IReadOnlyList<string?[]> finalRows = [];
        string? commandTag = null;
        var empty = false;
        char? transactionStatus = null;
        var notices = new List<PostgresNotice>();
        var parameters = new Dictionary<string, string>(StringComparer.Ordinal);
        List<byte[]>? copyData = null;
        IReadOnlyList<byte[]> finalCopyData = [];
        PGLiteException? error = null;

        var frames = new Reader(response);
        while (!frames.IsEmpty)
        {
            var tag = (char)frames.ReadByte();
            var length = frames.ReadInt32();
            if (length < sizeof(int)) throw InvalidMessage();
            var message = new Reader(frames.ReadBytes(length - sizeof(int)));

            switch (tag)
            {
                case 'T':
                    fields = ReadFields(ref message);
                    rows.Clear();
                    break;
                case 'D':
                    rows.Add(ReadRow(ref message, fields.Count));
                    break;
                case 'C':
                    commandTag = message.ReadString();
                    finalFields = fields;
                    finalRows = rows.ToArray();
                    finalCopyData = copyData is null ? [] : copyData.AsReadOnly();
                    fields = [];
                    rows.Clear();
                    copyData = null;
                    empty = false;
                    break;
                case 'I':
                    commandTag = null;
                    finalFields = [];
                    finalRows = [];
                    finalCopyData = [];
                    empty = true;
                    break;
                case 'E':
                    var databaseError = ReadNotice(ref message);
                    error ??= new PGLiteException(databaseError);
                    break;
                case 'N':
                    notices.Add(ReadNotice(ref message));
                    break;
                case 'S':
                    parameters[message.ReadString()] = message.ReadString();
                    break;
                case 'd':
                    (copyData ??= []).Add(message.ReadRemainingBytes().ToArray());
                    break;
                case 'Z':
                    transactionStatus = (char)message.ReadByte();
                    if (transactionStatus is not ('I' or 'T' or 'E')) throw InvalidMessage();
                    break;
                default:
                    continue;
            }

            if (!message.IsEmpty) throw InvalidMessage();
        }

        if (error is not null) throw error;
        if (transactionStatus is null || (commandTag is null && !empty)) throw InvalidMessage();
        return new(finalFields, finalRows, commandTag, empty, transactionStatus.Value, notices, parameters)
        {
            CopyData = finalCopyData,
        };
    }

    private static QueryField[] ReadFields(ref Reader message)
    {
        var fields = new QueryField[message.ReadUInt16()];
        for (var i = 0; i < fields.Length; i++)
        {
            fields[i] = new(message.ReadString(), message.ReadUInt32(), message.ReadInt16(), message.ReadUInt32(),
                message.ReadInt16(), message.ReadInt32(), message.ReadInt16());
        }
        return fields;
    }

    private static string?[] ReadRow(ref Reader message, int fieldCount)
    {
        var count = message.ReadUInt16();
        if (count != fieldCount) throw InvalidMessage();

        var values = new string?[count];
        for (var i = 0; i < count; i++)
        {
            var length = message.ReadInt32();
            if (length != -1) values[i] = Encoding.UTF8.GetString(message.ReadBytes(length));
        }
        return values;
    }

    private static PostgresNotice ReadNotice(ref Reader message)
    {
        string? severity = null, sqlState = null, text = null, detail = null;
        char field;
        while ((field = (char)message.ReadByte()) != '\0')
        {
            var value = message.ReadString();
            switch (field)
            {
                case 'S': severity = value; break;
                case 'C': sqlState = value; break;
                case 'M': text = value; break;
                case 'D': detail = value; break;
            }
        }
        return new(severity, sqlState, text ?? throw InvalidMessage(), detail);
    }

    private static InvalidDataException InvalidMessage() => new("Invalid or incomplete PostgreSQL query response.");

    private ref struct Reader(ReadOnlySpan<byte> bytes)
    {
        private ReadOnlySpan<byte> _remaining = bytes;
        public readonly bool IsEmpty => _remaining.IsEmpty;

        public ReadOnlySpan<byte> ReadBytes(int length)
        {
            if (length < 0 || length > _remaining.Length) throw InvalidMessage();
            var value = _remaining[..length];
            _remaining = _remaining[length..];
            return value;
        }

        public byte ReadByte() => ReadBytes(1)[0];
        public ReadOnlySpan<byte> ReadRemainingBytes() => ReadBytes(_remaining.Length);
        public short ReadInt16() => BinaryPrimitives.ReadInt16BigEndian(ReadBytes(sizeof(short)));
        public ushort ReadUInt16() => BinaryPrimitives.ReadUInt16BigEndian(ReadBytes(sizeof(ushort)));
        public int ReadInt32() => BinaryPrimitives.ReadInt32BigEndian(ReadBytes(sizeof(int)));
        public uint ReadUInt32() => BinaryPrimitives.ReadUInt32BigEndian(ReadBytes(sizeof(uint)));

        public string ReadString()
        {
            var end = _remaining.IndexOf((byte)0);
            if (end < 0) throw InvalidMessage();
            return Encoding.UTF8.GetString(ReadBytes(end + 1)[..end]);
        }
    }
}
