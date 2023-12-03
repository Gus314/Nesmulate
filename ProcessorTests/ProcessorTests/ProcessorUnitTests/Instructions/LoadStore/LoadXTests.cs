using Nesmulate;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.LoadStore
{
    [TestClass]
    public class LoadXTests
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
        public void CanLoadXImmediate()
        {
            byte loadValue = 12;
            var addressResolver = new ImmediateAddressing(loadValue);

            Assert.AreEqual(0, registers.XIndex);
            var loadX = new LoadX(registers, addressResolver);
            loadX.Execute();
            Assert.AreEqual(loadValue, registers.XIndex);
        }

        [TestMethod]
        public void CanLoadXAbsolute()
        {
            byte loadValue = 12;
            byte loadAddress = 123;
            memory.Entries[loadAddress] = loadValue;

            var addressResolver = new AbsoluteAddressing(loadAddress, memory);

            Assert.AreEqual(0, registers.XIndex);
            var loadX = new LoadX(registers, addressResolver);
            loadX.Execute();
            Assert.AreEqual(loadValue, registers.XIndex);
        }
    }
}