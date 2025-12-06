using PGLite.Net.Helper;
using System.Text;
using Wasmtime;

namespace PGLiteNet.Helper
{
    internal static class WasmCodeHelper
    {

        /// <summary>
        /// returns code fragments that help scaffold the WASM binding implementation.
        /// TODO: make this a T4 template to generate an interface defintion from this
        /// so that changes to the WASM module will be detected by the compiler when
        /// the interface changed, but not the implementation.
        /// </summary>
        /// <param name="imports"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static string GenerateCodeForImports(this IReadOnlyList<Import> imports)
        {
            var moduleImports = new StringBuilder();
            var callbackFunctions = new StringBuilder();

            foreach (var import in imports)
            {
                if (import is FunctionImport functionImport)
                {
                    var callbackFunctionName = $"{import.ModuleName}_{import.Name}_Callback".ToPascalCase();

                    callbackFunctions.AppendLine($"private void {callbackFunctionName}(Caller caller, ReadOnlySpan<ValueBox> arguments, Span<ValueBox> results) \r\n{{\r\n throw new NotImplementedException();\r\n }}\r\n");

                    var argumentTypes = $"[{string.Join(", ", functionImport.Parameters.Select(p => "ValueKind." + p.ToString()))}]";
                    var resultTypes = $"[{string.Join(", ", functionImport.Results.Select(r => "ValueKind." + r.ToString()))}]";
                    moduleImports.AppendLine($"linker.Define(\"{import.ModuleName}\", \"{import.Name}\", Function.FromCallback(store, {callbackFunctionName}, {argumentTypes}, {resultTypes}));");
                }
                else if (import is GlobalImport globalImport)
                {

                }
                else if (import is MemoryImport memoryImport)
                {

                }
                else if (import is TableImport tableImport)
                {

                }
                else
                {
                    throw new NotImplementedException($"Type of impot has not been implemented: {import.GetType().Name}");
                }
            }

            return callbackFunctions.ToString() + "\r\n\r\n" + moduleImports.ToString();
        }

    }
}
