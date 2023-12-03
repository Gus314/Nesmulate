using Nesmulate;

namespace NesTests
{
    [TestClass]
    public class TopLevelTest
    {
        [TestMethod]
        public void RunTest()
        {
            var nes = new Nes();
            nes.Start();
        }
    }
}
