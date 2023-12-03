using Nesmulate.Processing;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.IncDec
{
    [TestClass]
    public class IncCTests
    {
        CPU cpu = null;

        [TestInitialize]
        public void Setup()
        {
            cpu = new CPU();
        }

        public void IncrementToZero()
        {
            cpu.Memory.Entries[0] = 0xFF;

            // TODO: Implement tests. var increment = new IncC();

        }

        public void IncrementToNegative()
        {

        }

        public void IncrementToPositive()
        {

        }
    }
}
