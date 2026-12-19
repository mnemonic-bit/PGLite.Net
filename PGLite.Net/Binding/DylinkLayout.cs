using System.Text;

namespace PGLiteNet.Binding;

internal readonly record struct DylinkLayout(int MemorySize, int MemoryAlignment, int TableSize, int TableAlignment)
{
    public static DylinkLayout Read(byte[] wasm)
    {
        if (!wasm.AsSpan().StartsWith("\0asm"u8)) throw new InvalidDataException("Invalid WASM header.");
        var cursor = 8;
        while (cursor < wasm.Length)
        {
            var id = wasm[cursor++];
            var length = ReadLeb(wasm, ref cursor);
            var end = checked(cursor + length);
            if (end > wasm.Length) throw new InvalidDataException("Invalid WASM section.");
            if (id == 0)
            {
                var nameLength = ReadLeb(wasm, ref cursor);
                var name = Encoding.UTF8.GetString(wasm, cursor, nameLength);
                cursor += nameLength;
                if (name == "dylink.0")
                {
                    while (cursor < end)
                    {
                        var subsection = wasm[cursor++];
                        var size = ReadLeb(wasm, ref cursor);
                        if (subsection == 1)
                            return new(ReadLeb(wasm, ref cursor), ReadLeb(wasm, ref cursor),
                                ReadLeb(wasm, ref cursor), ReadLeb(wasm, ref cursor));
                        cursor += size;
                    }
                }
            }
            cursor = end;
        }
        throw new InvalidDataException("Missing WASM dynamic link metadata.");
    }

    private static int ReadLeb(byte[] bytes, ref int cursor)
    {
        var value = 0;
        for (var shift = 0; shift < 35 && cursor < bytes.Length; shift += 7)
        {
            var b = bytes[cursor++];
            value |= (b & 127) << shift;
            if ((b & 128) == 0) return value;
        }
        throw new InvalidDataException("Invalid WASM LEB128 field.");
    }
}
