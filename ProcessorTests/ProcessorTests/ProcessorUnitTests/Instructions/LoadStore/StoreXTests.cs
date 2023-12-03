using Nesmulate;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.LoadStore
{
    [TestClass]
    public class StoreXTests
    {
        private Registers registers = null;
        private Memory memory = null;

        [TestInitialize]
        public void Setup()
        {
            registers = new Registers();
            memory = new Memory();
        }

        [TestMethod]
        public void CanStoreXAbsolute()
        {
            byte storeValue = 12;
            byte storeAddress = 123;

            registers.XIndex = storeValue;
            Assert.AreEqual(storeValue, registers.XIndex);

            var addressResolver = new AbsoluteAddressing(storeAddress, memory);

            Assert.AreEqual(0, memory.Entries[storeAddress]);
            var storeX = new StoreX(registers, addressResolver);
            storeX.Execute();

            Assert.AreEqual(storeValue, memory.Entries[storeAddress]);
        }
    }
}