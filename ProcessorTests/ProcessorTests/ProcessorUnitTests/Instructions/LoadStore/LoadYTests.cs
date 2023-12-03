using Nesmulate;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.LoadStore
{
    [TestClass]
    public class LoadYTests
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
        public void CanLoadYImmediate()
        {
            byte loadValue = 12;
            var addressResolver = new ImmediateAddressing(loadValue);

            Assert.AreEqual(0, registers.YIndex);
            var loadY = new LoadY(registers, addressResolver);
            loadY.Execute();
            Assert.AreEqual(loadValue, registers.YIndex);
        }

        [TestMethod]
        public void CanLoadYAbsolute()
        {
            byte loadValue = 12;
            byte loadAddress = 123;
            memory.Entries[loadAddress] = loadValue;

            var addressResolver = new AbsoluteAddressing(loadAddress, memory);

            Assert.AreEqual(0, registers.YIndex);
            var loadY = new LoadY(registers, addressResolver);
            loadY.Execute();
            Assert.AreEqual(loadValue, registers.YIndex);
        }
    }
}