using Wasmtime;

namespace PGLiteNet.Binding
{
    internal class PgLiteWasmBinding
    {

        public PgLiteWasmBinding(string wasmFileName)
        {
            _engine = new Engine();
            _module = Module.FromFile(_engine, "pglite.wasm");

            _store = new Store(_engine);
            _linker = new Linker(_engine);

            LinkModule();

            _instance = _linker.Instantiate(_store, _module);
        }

        public Instance Instance => _instance;


        private Engine _engine;
        private Module _module;
        private Linker _linker;
        private Store _store;
        private Instance _instance;


        private void LinkModule()
        {
            LinkGlobalImports();
            LinkMemoryImports();
            LinkTableImports();
            LinkFunctionImports();
        }

        private void LinkGlobalImports()
        {
            var memoryBaseGlobal = new Global(_store, ValueKind.Int32, 0, Mutability.Immutable); // initial value 0, mutable
            _linker.Define("env", "__memory_base", memoryBaseGlobal);

            var stackPointerGlobal = new Global(_store, ValueKind.Int32, 0, Mutability.Mutable); // initial value 0, mutable
            _linker.Define("env", "__stack_pointer", stackPointerGlobal);

            var tableBaseGlobal = new Global(_store, ValueKind.Int32, 0, Mutability.Immutable); // initial value 0, mutable
            _linker.Define("env", "__table_base", tableBaseGlobal);

            var heapBaseGlobal = new Global(_store, ValueKind.Int32, 0, Mutability.Mutable); // initial value 0, mutable
            _linker.Define("GOT.mem", "__heap_base", heapBaseGlobal);
        }

        private void LinkMemoryImports()
        {
            var memory = new Memory(_store, 256, 32768, false);
            _linker.Define("env", "memory", memory);
        }

        private void LinkTableImports()
        {
            var table = new Table(_store, TableKind.FuncRef, null, 5608, 4294967295);
            _linker.Define("env", "__indirect_function_table", table);
        }

        #region Callbacks
        private void EnvInvokeIiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeVCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeJCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeICallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvExitCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvGetaddrinfoCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeVjiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenForceExitCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenAsmConstIntCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvGetnameinfoCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeJiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeJiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeJiiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeJiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiijiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeVijijiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeVijiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIijiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiiiiiiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiijCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeVjCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViijiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeVijCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIjCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiijiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiijCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeVidCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIjiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViijiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiijiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViijiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViijCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeJiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeViiiiiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvAssertFailCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeDiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIdCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIjiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvInvokeIiiiiiiiiiiCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1EnvironSizesGetCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1EnvironGetCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1ProcExitCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvAbortJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallFaccessatCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallChdirCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallChmodCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1ClockTimeGetCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdCloseCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallDupCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallDup3Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvDlopenJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvDlsymJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenDateNowCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallFdatasyncCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallOpenatCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallFcntl64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallIoctlCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdWriteCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdReadCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallFstat64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallStat64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallNewfstatatCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallLstat64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdSyncCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallFtruncate64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallGetcwdCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdFdstatGetCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenGetNowCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdSeekCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallMkdiratCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvTzsetJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvLocaltimeJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvGmtimeJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvMunmapJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvMmapJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallPipeCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallFadvise64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallFallocateCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdPreadCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void WasiSnapshotPreview1FdPwriteCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenRuntimeKeepaliveClearCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvCallSighandlerCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallGetdents64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallReadlinkatCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallUnlinkatCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallRmdirCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallRenameatCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallNewselectCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSetitimerJsCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallSymlinkatCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenSystemCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallTruncate64Callback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenResizeHeapCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvEmscriptenThrowLongjmpCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallBindCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallRecvfromCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallSendtoCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }

        private void EnvSyscallSocketCallback(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results)
        {
            throw new NotImplementedException();
        }
        #endregion Callbacks

        private void LinkFunctionImports()
        {
            _linker.Define("env", "invoke_iii", Function.FromCallback(_store, EnvInvokeIiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viiii", Function.FromCallback(_store, EnvInvokeViiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_vi", Function.FromCallback(_store, EnvInvokeViCallback, [ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_v", Function.FromCallback(_store, EnvInvokeVCallback, [ValueKind.Int32], []));
            _linker.Define("env", "invoke_j", Function.FromCallback(_store, EnvInvokeJCallback, [ValueKind.Int32], [ValueKind.Int64]));
            _linker.Define("env", "invoke_viiiiii", Function.FromCallback(_store, EnvInvokeViiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_vii", Function.FromCallback(_store, EnvInvokeViiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_iiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_i", Function.FromCallback(_store, EnvInvokeICallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_ii", Function.FromCallback(_store, EnvInvokeIiCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viii", Function.FromCallback(_store, EnvInvokeViiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "exit", Function.FromCallback(_store, EnvExitCallback, [ValueKind.Int32], []));
            _linker.Define("env", "getaddrinfo", Function.FromCallback(_store, EnvGetaddrinfoCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_vji", Function.FromCallback(_store, EnvInvokeVjiCallback, [ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], []));
            _linker.Define("env", "invoke_iiii", Function.FromCallback(_store, EnvInvokeIiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiii", Function.FromCallback(_store, EnvInvokeIiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viiiiiiiii", Function.FromCallback(_store, EnvInvokeViiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "emscripten_force_exit", Function.FromCallback(_store, EnvEmscriptenForceExitCallback, [ValueKind.Int32], []));
            _linker.Define("env", "emscripten_asm_const_int", Function.FromCallback(_store, EnvEmscriptenAsmConstIntCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "getnameinfo", Function.FromCallback(_store, EnvGetnameinfoCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viiiii", Function.FromCallback(_store, EnvInvokeViiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_jii", Function.FromCallback(_store, EnvInvokeJiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int64]));
            _linker.Define("env", "invoke_ji", Function.FromCallback(_store, EnvInvokeJiCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int64]));
            _linker.Define("env", "invoke_jiiiiiiiii", Function.FromCallback(_store, EnvInvokeJiiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int64]));
            _linker.Define("env", "invoke_jiiiiii", Function.FromCallback(_store, EnvInvokeJiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int64]));
            _linker.Define("env", "invoke_iiiiiiiiiiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiijii", Function.FromCallback(_store, EnvInvokeIiiijiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_vijiji", Function.FromCallback(_store, EnvInvokeVijijiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], []));
            _linker.Define("env", "invoke_viji", Function.FromCallback(_store, EnvInvokeVijiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], []));
            _linker.Define("env", "invoke_iiji", Function.FromCallback(_store, EnvInvokeIijiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiiiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiiiiiiiiiiiiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiiiiiiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiij", Function.FromCallback(_store, EnvInvokeIiiijCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_vj", Function.FromCallback(_store, EnvInvokeVjCallback, [ValueKind.Int32, ValueKind.Int64], []));
            _linker.Define("env", "invoke_iiiiiiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viiji", Function.FromCallback(_store, EnvInvokeViijiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], []));
            _linker.Define("env", "invoke_viiiiiiii", Function.FromCallback(_store, EnvInvokeViiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_vij", Function.FromCallback(_store, EnvInvokeVijCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int64], []));
            _linker.Define("env", "invoke_ij", Function.FromCallback(_store, EnvInvokeIjCallback, [ValueKind.Int32, ValueKind.Int64], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viiiiiii", Function.FromCallback(_store, EnvInvokeViiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_viiiji", Function.FromCallback(_store, EnvInvokeViiijiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], []));
            _linker.Define("env", "invoke_iiij", Function.FromCallback(_store, EnvInvokeIiijCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64], [ValueKind.Int32]));
            _linker.Define("env", "invoke_vid", Function.FromCallback(_store, EnvInvokeVidCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Float64], []));
            _linker.Define("env", "invoke_ijiiiiii", Function.FromCallback(_store, EnvInvokeIjiiiiiiCallback, [ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viijii", Function.FromCallback(_store, EnvInvokeViijiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_iiiiiji", Function.FromCallback(_store, EnvInvokeIiiiijiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_viijiiii", Function.FromCallback(_store, EnvInvokeViijiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_viij", Function.FromCallback(_store, EnvInvokeViijCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64], []));
            _linker.Define("env", "invoke_jiiii", Function.FromCallback(_store, EnvInvokeJiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int64]));
            _linker.Define("env", "invoke_viiiiiiiiiiii", Function.FromCallback(_store, EnvInvokeViiiiiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "__assert_fail", Function.FromCallback(_store, EnvAssertFailCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "invoke_di", Function.FromCallback(_store, EnvInvokeDiCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Float64]));
            _linker.Define("env", "invoke_id", Function.FromCallback(_store, EnvInvokeIdCallback, [ValueKind.Int32, ValueKind.Float64], [ValueKind.Int32]));
            _linker.Define("env", "invoke_ijiiiii", Function.FromCallback(_store, EnvInvokeIjiiiiiCallback, [ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "invoke_iiiiiiiiiii", Function.FromCallback(_store, EnvInvokeIiiiiiiiiiiCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "environ_sizes_get", Function.FromCallback(_store, WasiSnapshotPreview1EnvironSizesGetCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "environ_get", Function.FromCallback(_store, WasiSnapshotPreview1EnvironGetCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "proc_exit", Function.FromCallback(_store, WasiSnapshotPreview1ProcExitCallback, [ValueKind.Int32], []));
            _linker.Define("env", "_abort_js", Function.FromCallback(_store, EnvAbortJsCallback, [], []));
            _linker.Define("env", "__syscall_faccessat", Function.FromCallback(_store, EnvSyscallFaccessatCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_chdir", Function.FromCallback(_store, EnvSyscallChdirCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_chmod", Function.FromCallback(_store, EnvSyscallChmodCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "clock_time_get", Function.FromCallback(_store, WasiSnapshotPreview1ClockTimeGetCallback, [ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "fd_close", Function.FromCallback(_store, WasiSnapshotPreview1FdCloseCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_dup", Function.FromCallback(_store, EnvSyscallDupCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_dup3", Function.FromCallback(_store, EnvSyscallDup3Callback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "_dlopen_js", Function.FromCallback(_store, EnvDlopenJsCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "_dlsym_js", Function.FromCallback(_store, EnvDlsymJsCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "emscripten_date_now", Function.FromCallback(_store, EnvEmscriptenDateNowCallback, [], [ValueKind.Float64]));
            _linker.Define("env", "__syscall_fdatasync", Function.FromCallback(_store, EnvSyscallFdatasyncCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_openat", Function.FromCallback(_store, EnvSyscallOpenatCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_fcntl64", Function.FromCallback(_store, EnvSyscallFcntl64Callback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_ioctl", Function.FromCallback(_store, EnvSyscallIoctlCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "fd_write", Function.FromCallback(_store, WasiSnapshotPreview1FdWriteCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "fd_read", Function.FromCallback(_store, WasiSnapshotPreview1FdReadCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_fstat64", Function.FromCallback(_store, EnvSyscallFstat64Callback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_stat64", Function.FromCallback(_store, EnvSyscallStat64Callback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_newfstatat", Function.FromCallback(_store, EnvSyscallNewfstatatCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_lstat64", Function.FromCallback(_store, EnvSyscallLstat64Callback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "fd_sync", Function.FromCallback(_store, WasiSnapshotPreview1FdSyncCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_ftruncate64", Function.FromCallback(_store, EnvSyscallFtruncate64Callback, [ValueKind.Int32, ValueKind.Int64], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_getcwd", Function.FromCallback(_store, EnvSyscallGetcwdCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "fd_fdstat_get", Function.FromCallback(_store, WasiSnapshotPreview1FdFdstatGetCallback, [ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "emscripten_get_now", Function.FromCallback(_store, EnvEmscriptenGetNowCallback, [], [ValueKind.Float64]));
            _linker.Define("wasi_snapshot_preview1", "fd_seek", Function.FromCallback(_store, WasiSnapshotPreview1FdSeekCallback, [ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_mkdirat", Function.FromCallback(_store, EnvSyscallMkdiratCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "_tzset_js", Function.FromCallback(_store, EnvTzsetJsCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "_localtime_js", Function.FromCallback(_store, EnvLocaltimeJsCallback, [ValueKind.Int64, ValueKind.Int32], []));
            _linker.Define("env", "_gmtime_js", Function.FromCallback(_store, EnvGmtimeJsCallback, [ValueKind.Int64, ValueKind.Int32], []));
            _linker.Define("env", "_munmap_js", Function.FromCallback(_store, EnvMunmapJsCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64], [ValueKind.Int32]));
            _linker.Define("env", "_mmap_js", Function.FromCallback(_store, EnvMmapJsCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_pipe", Function.FromCallback(_store, EnvSyscallPipeCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_fadvise64", Function.FromCallback(_store, EnvSyscallFadvise64Callback, [ValueKind.Int32, ValueKind.Int64, ValueKind.Int64, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_fallocate", Function.FromCallback(_store, EnvSyscallFallocateCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int64], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "fd_pread", Function.FromCallback(_store, WasiSnapshotPreview1FdPreadCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("wasi_snapshot_preview1", "fd_pwrite", Function.FromCallback(_store, WasiSnapshotPreview1FdPwriteCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int64, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "_emscripten_runtime_keepalive_clear", Function.FromCallback(_store, EnvEmscriptenRuntimeKeepaliveClearCallback, [], []));
            _linker.Define("env", "__call_sighandler", Function.FromCallback(_store, EnvCallSighandlerCallback, [ValueKind.Int32, ValueKind.Int32], []));
            _linker.Define("env", "__syscall_getdents64", Function.FromCallback(_store, EnvSyscallGetdents64Callback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_readlinkat", Function.FromCallback(_store, EnvSyscallReadlinkatCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_unlinkat", Function.FromCallback(_store, EnvSyscallUnlinkatCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_rmdir", Function.FromCallback(_store, EnvSyscallRmdirCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_renameat", Function.FromCallback(_store, EnvSyscallRenameatCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall__newselect", Function.FromCallback(_store, EnvSyscallNewselectCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "_setitimer_js", Function.FromCallback(_store, EnvSetitimerJsCallback, [ValueKind.Int32, ValueKind.Float64], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_symlinkat", Function.FromCallback(_store, EnvSyscallSymlinkatCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "_emscripten_system", Function.FromCallback(_store, EnvEmscriptenSystemCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_truncate64", Function.FromCallback(_store, EnvSyscallTruncate64Callback, [ValueKind.Int32, ValueKind.Int64], [ValueKind.Int32]));
            _linker.Define("env", "emscripten_resize_heap", Function.FromCallback(_store, EnvEmscriptenResizeHeapCallback, [ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "_emscripten_throw_longjmp", Function.FromCallback(_store, EnvEmscriptenThrowLongjmpCallback, [], []));
            _linker.Define("env", "__syscall_bind", Function.FromCallback(_store, EnvSyscallBindCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_recvfrom", Function.FromCallback(_store, EnvSyscallRecvfromCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_sendto", Function.FromCallback(_store, EnvSyscallSendtoCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
            _linker.Define("env", "__syscall_socket", Function.FromCallback(_store, EnvSyscallSocketCallback, [ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32, ValueKind.Int32], [ValueKind.Int32]));
        }
    }
}
