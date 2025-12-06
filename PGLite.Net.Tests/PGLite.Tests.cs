namespace PGLiteNet.Tests
{
    public partial class PGLiteTests
    {

        [Fact]
        public void Test1()
        {
            var pgLite = new PGLite();
            pgLite.LoadWasm();
        }

    }
}