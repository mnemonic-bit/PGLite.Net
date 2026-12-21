using System.Text;
using Wasmtime;

namespace PGLiteNet.Binding;

internal sealed class PgLiteWasmBinding : IDisposable
{
    private const int MemoryBase = 1024, TableBase = 1, StackSize = 65536;
    private readonly Engine _engine;
    private readonly Store _store;
    private readonly EmscriptenVfs _vfs;
    private readonly Global _stack;
    private readonly Global _heap;
    private readonly Dictionary<(string Module, string Name), Function> _hostFunctions = [];
    private readonly Dictionary<int, SideModule> _handles = [];
    private readonly Dictionary<string, SideModule> _libraries = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _functionAddresses = new(StringComparer.Ordinal);
    private readonly Instance _instance;
    private readonly Memory _memory;
    private readonly Table _table;
    private readonly EmscriptenSyscalls _syscalls;
    private readonly EncodingConversionImports _encoding;
    private byte[] _request = [];
    private int _requestOffset;
    private int _tempRet0;
    private readonly MemoryStream _response = new();

    private sealed class LongJump : Exception;
    private sealed class ProcessExit(int status) : Exception($"PostgreSQL exited with status {status}.")
    {
        public int Status { get; } = status;
    }
    private sealed record SideModule(Module Module, Instance Instance, int Base);

    public PgLiteWasmBinding(string directory, PGLiteStorage storage)
    {
        var wasmPath = RequireWasmAsset(directory, "pglite.wasm");
        var dataPath = RequireWasmAsset(directory, "pglite.data");
        var manifestPath = RequireWasmAsset(directory, "pglite.data.manifest.json");
        var wasm = File.ReadAllBytes(wasmPath);
        _vfs = new(dataPath, manifestPath, storage);
        _engine = new Engine();
        _store = new Store(_engine);

        try
        {
            var layout = DylinkLayout.Read(wasm);
            var stackTop = Align(MemoryBase + layout.MemorySize + StackSize, 16);
            _memory = new Memory(_store, 256, 32768, false);
            _table = new Table(_store, TableKind.FuncRef, null, (uint)(TableBase + layout.TableSize), uint.MaxValue);
            _stack = new Global(_store, ValueKind.Int32, stackTop, Mutability.Mutable);
            _heap = new Global(_store, ValueKind.Int32, stackTop, Mutability.Mutable);
            _syscalls = new EmscriptenSyscalls(_memory, _vfs, InvokeInt, InvokeVoid);
            _encoding = new EncodingConversionImports(_memory, InvokeInt, InvokeVoid);
            using var module = Module.FromBytes(_engine, "pglite.wasm", wasm);
            using var linker = new Linker(_engine);
            Link(module, linker, MemoryBase, TableBase);
            _instance = linker.Instantiate(_store, module);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private static string RequireWasmAsset(string directory, string fileName)
    {
        var path = Path.Combine(directory, fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException(
                $"PostgreSQL WASM asset '{path}' is missing. Install a PGLite.Net.Engine.Postgres<Major> NuGet package (for example, PGLite.Net.Engine.Postgres17) in your application project.",
                path);
        return path;
    }

    public void Boot()
    {
        try
        {
            InvokeVoid("__wasm_apply_data_relocs", []);
            InvokeVoid("__wasm_call_ctors", []);
            RunMain();
            var read = AddFunction(Function.FromCallback(_store, (int pointer, int maxLength) =>
            {
                var count = Math.Min(maxLength, _request.Length - _requestOffset);
                _request.AsSpan(_requestOffset, count).CopyTo(_memory.GetSpan(pointer, count));
                _requestOffset += count;
                return count;
            }));
            var write = AddFunction(Function.FromCallback(_store, (int pointer, int length) =>
            {
                _response.Write(_memory.GetSpan(pointer, length));
                return length;
            }));
            InvokeVoid("set_read_write_cbs", [read, write]);
            var hasDatabase = _vfs.HasDatabase;
            var status = InvokeInt("pgl_initdb", []);
            if ((status & 7) != (hasDatabase ? 6 : 2))
                throw new InvalidOperationException($"pgl_initdb failed with flags 0x{status:x}.");
            InvokeVoid("pgl_backend", []);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException($"Could not boot PGlite. PostgreSQL output:\n{_vfs.Diagnostics}", e);
        }
    }

    public byte[] ExecProtocol(ReadOnlySpan<byte> message)
    {
        if (message.IsEmpty) throw new ArgumentException("A PostgreSQL wire message cannot be empty.", nameof(message));

        _request = message.ToArray();
        _requestOffset = 0;
        _response.SetLength(0);
        try
        {
            InvokeVoid("interactive_one", [message.Length, message[0]]);
            return _response.ToArray();
        }
        finally
        {
            _request = [];
            _requestOffset = 0;
            _response.SetLength(0);
        }
    }

    public void Save(string path) => _vfs.Save(path);

    private void RunMain()
    {
        string[] args = ["/tmp/pglite/bin/postgres", "PGDATA=" + EmscriptenVfs.DataDirectory, "PREFIX=/tmp/pglite",
            "PGUSER=postgres", "PGDATABASE=template1", "MODE=REACT", "REPL=N"];
        try
        {
            var argv = InvokeInt("malloc", [(args.Length + 1) * sizeof(int)]);
            for (var i = 0; i < args.Length; i++)
            {
                var bytes = Encoding.UTF8.GetBytes(args[i] + '\0');
                var pointer = InvokeInt("malloc", [bytes.Length]);
                bytes.CopyTo(_memory.GetSpan(pointer, bytes.Length));
                _memory.WriteInt32(argv + i * sizeof(int), pointer);
            }
            _memory.WriteInt32(argv + args.Length * sizeof(int), 0);
            var result = InvokeInt("__main_argc_argv", [args.Length, argv]);
            if (result != 0) throw new ProcessExit(result);
        }
        catch (Exception e) when (e.InnerException is ProcessExit { Status: 0 })
        {
        }
    }

    private void Link(Module module, Linker linker, int memoryBase, int tableBase, List<(Global Global, string Name)>? pending = null)
    {
        foreach (var import in module.Imports.DistinctBy(x => (x.ModuleName, x.Name)))
        {
            var (ns, name) = (import.ModuleName, import.Name);
            switch (import)
            {
                case MemoryImport:
                    linker.Define(ns, name, _memory);
                    break;
                case TableImport:
                    linker.Define(ns, name, _table);
                    break;
                case GlobalImport:
                    Global global = (ns, name) switch
                    {
                        ("env", "__memory_base") => new(_store, ValueKind.Int32, memoryBase, Mutability.Immutable),
                        ("env", "__table_base") => new(_store, ValueKind.Int32, tableBase, Mutability.Immutable),
                        ("env", "__stack_pointer") => _stack,
                        ("GOT.mem", "__heap_base") => _heap,
                        ("GOT.mem", _) when pending is not null => new(_store, ValueKind.Int32, GlobalAddress(_instance, name, MemoryBase), Mutability.Mutable),
                        ("GOT.func", _) when pending is not null => new(_store, ValueKind.Int32, 0, Mutability.Mutable),
                        _ => throw new NotSupportedException($"Unknown WASM global: {ns}.{name}"),
                    };
                    if (ns == "GOT.func") pending!.Add((global, name));
                    linker.Define(ns, name, global);
                    break;
                case FunctionImport function:
                    if (!_hostFunctions.TryGetValue((ns, name), out var definition))
                    {
                        if (pending is not null)
                            definition = FindFunction(name);
                        if (definition is null)
                        {
                            var isEncodingImport = pending is not null && ns == "env" && _encoding.Supports(name);
                            definition = Function.FromCallback(_store, (_, args, results) =>
                            {
                                if (isEncodingImport) _encoding.Dispatch(name, args, results);
                                else Dispatch(function, args, results);
                            }, function.Parameters, function.Results);
                            _hostFunctions.Add((ns, name), definition);
                        }
                    }
                    linker.Define(ns, name, definition);
                    break;
                default:
                    throw new NotSupportedException($"Unknown WASM import: {ns}.{name}");
            }
        }
    }

    private void Dispatch(FunctionImport import, ReadOnlySpan<ValueBox> args, Span<ValueBox> result)
    {
        var name = import.Name;
        if (name.StartsWith("invoke_", StringComparison.Ordinal))
        {
            var fn = (Function)(_table.GetElement((uint)args[0].AsInt32())
                ?? throw new InvalidOperationException($"Empty Emscripten table slot: {args[0].AsInt32()}"));
            var stack = InvokeInt("emscripten_stack_get_current", []);
            try
            {
                var value = fn.Invoke(args[1..]);
                if (!result.IsEmpty)
                    result[0] = value switch
                    {
                        int i => (ValueBox)i, long i => (ValueBox)i, float f => (ValueBox)f, double d => (ValueBox)d,
                        _ => throw new InvalidOperationException($"Unexpected return value for {name}."),
                    };
            }
            catch (Exception e)
            {
                InvokeVoid("_emscripten_stack_restore", [stack]);
                if (e.InnerException is not LongJump) throw;
                InvokeVoid("setThrew", [1, 0]);
                if (!result.IsEmpty)
                    result[0] = import.Results[0] switch
                    {
                        ValueKind.Int32 => (ValueBox)0, ValueKind.Int64 => (ValueBox)0L,
                        ValueKind.Float32 => (ValueBox)0f, ValueKind.Float64 => (ValueBox)0d,
                        _ => throw new InvalidOperationException($"Unexpected result type for {name}."),
                    };
            }
            return;
        }

        switch (name)
        {
            case "exit": case "proc_exit": case "emscripten_force_exit":
                throw new ProcessExit(args[0].AsInt32());
            case "_emscripten_throw_longjmp":
                throw new LongJump();
            case "__assert_fail":
                throw new InvalidOperationException($"WASM assertion: {ReadString(args[0].AsInt32())} ({ReadString(args[1].AsInt32())}:{args[2].AsInt32()}).");
            case "_abort_js":
                throw new InvalidOperationException("The WASM runtime aborted.");
            case "emscripten_asm_const_int":
                result[0] = RunAsmConst(args[0].AsInt32());
                return;
            case "_emscripten_runtime_keepalive_clear":
                return;
            case "_dlopen_js":
                result[0] = OpenLibrary(args[0].AsInt32());
                return;
            case "_dlsym_js":
                result[0] = LookupSymbol(args[0].AsInt32(), ReadString(args[1].AsInt32()));
                return;
            case "__call_sighandler":
                (_table.GetElement((uint)args[0].AsInt32()) as Function)?.Invoke([args[1].AsInt32()]);
                return;
            case "emscripten_resize_heap":
                result[0] = ResizeHeap((uint)args[0].AsInt32());
                return;
            case "setTempRet0":
                _tempRet0 = args[0].AsInt32();
                return;
            case "getTempRet0":
                result[0] = _tempRet0;
                return;
        }
        _syscalls.Dispatch(import, args, result);
    }

    private static int RunAsmConst(int code) => code switch
    {
        // The three upstream EM_ASM handlers configure worker postMessage and JS stdin.
        // The C# host is not a worker and uses the WASM table read/write callbacks.
        2537480 or 2537652 or 2537781 => 0,
        _ => throw new NotSupportedException($"Unknown PGlite EM_ASM handler at {code}."),
    };

    private int ResizeHeap(uint size)
    {
        if (size > 32768L * 65536) return 0;
        var delta = (size + 65535L) / 65536 - _memory.GetSize();
        try { if (delta > 0) _memory.Grow(delta); return 1; }
        catch (WasmtimeException) { return 0; }
    }

    private int OpenLibrary(int handle)
    {
        var path = _vfs.Resolve(ReadString(handle + 36));
        if (!_libraries.TryGetValue(path, out var library))
        {
            var bytes = _vfs.ReadFile(path);
            var layout = DylinkLayout.Read(bytes);
            var alignment = 1 << layout.MemoryAlignment;
            var allocation = InvokeInt("calloc", [checked(layout.MemorySize + alignment - 1), 1]);
            if (allocation == 0) throw new OutOfMemoryException("Could not allocate PGlite side module memory.");
            var memoryBase = Align(allocation, alignment);
            var tableSize = checked((int)_table.GetSize());
            var tableBase = Align(tableSize, 1 << layout.TableAlignment);
            _table.Grow((uint)(tableBase - tableSize + layout.TableSize), null);
            var module = Module.FromBytes(_engine, path, bytes);
            try
            {
                using var linker = new Linker(_engine);
                var pending = new List<(Global Global, string Name)>();
                Link(module, linker, memoryBase, tableBase, pending);
                var instance = linker.Instantiate(_store, module);
                foreach (var (global, name) in pending)
                {
                    var fn = instance.GetFunction(name) ?? FindFunction(name)
                        ?? throw new InvalidOperationException($"Unresolved PGlite side module function: {name}");
                    global.SetValue(GetFunctionAddress(path, name, fn));
                }
                instance.GetFunction("__wasm_apply_data_relocs")?.Invoke();
                instance.GetFunction("__wasm_call_ctors")?.Invoke();
                _libraries.Add(path, library = new SideModule(module, instance, memoryBase));
            }
            catch
            {
                module.Dispose();
                throw;
            }
        }
        _handles[handle] = library;
        return 1;
    }

    private Function? FindFunction(string name) => _instance.GetFunction(name)
        ?? _libraries.Values.Select(x => x.Instance.GetFunction(name)).FirstOrDefault(f => f is not null);

    private int LookupSymbol(int handle, string name)
    {
        if (!_handles.TryGetValue(handle, out var library)) return 0;
        return library.Instance.GetFunction(name) is { } function
            ? GetFunctionAddress(library.Module.Name ?? handle.ToString(), name, function)
            : GlobalAddress(library.Instance, name, library.Base);
    }

    private int GetFunctionAddress(string scope, string name, Function function)
    {
        var key = scope + ":" + name;
        if (!_functionAddresses.TryGetValue(key, out var address))
            _functionAddresses.Add(key, address = AddFunction(function));
        return address;
    }

    private int AddFunction(Function function)
    {
        var index = checked((int)_table.Grow(1, null));
        _table.SetElement((uint)index, function);
        return index;
    }

    private static int GlobalAddress(Instance instance, string name, int memoryBase) =>
        instance.GetGlobal(name)?.GetValue() is int offset ? memoryBase + offset : 0;

    private static int Align(int size, int alignment) => checked((size + alignment - 1) & -alignment);

    private Function Export(string name) =>
        _instance.GetFunction(name) ?? throw new MissingMethodException($"Missing PGlite WASM export: {name}");

    private string ReadString(int pointer) => _memory.ReadNullTerminatedString(pointer);
    private int InvokeInt(string name, ValueBox[] args) => (int)Export(name).Invoke(args)!;
    private void InvokeVoid(string name, ValueBox[] args) => Export(name).Invoke(args);

    public void Dispose()
    {
        foreach (var library in _libraries.Values) library.Module.Dispose();
        _store.Dispose();
        _engine.Dispose();
        _response.Dispose();
        _vfs.Dispose();
    }
}
