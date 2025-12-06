using PGLiteNet.Binding;
using PGLiteNet.Helper;
using Wasmtime;

using Float64 = double;

namespace PGLiteNet
{
    public class PGLite
    {

        public PGLite() { }

        public void LoadWasm()
        {
            //TODO: remove later
            //var code = module.Imports.GenerateCodeForImports();

            var binding = new PgLiteWasmBinding("pglite.wasm");
            var instance = binding.Instance;

            var memory = instance.GetMemory("memory");
            var ctor = instance.GetFunction("__wasm_call_ctors");
            ctor.Invoke();
        }

    }
}
