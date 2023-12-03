using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.StatusChanges
{
    [TestClass]
    public class ClearCarryFlagTests
    {
        private Registers registers = null;

        [TestInitialize]
        public void Setup()
        {
            registers = new Registers();
        }


        [TestMethod]
        public void SetCarryFlagIsCleared()
        {
            registers.Status |= Status.Carry;
            Assert.IsTrue(registers.Status.HasFlag(Status.Carry));
            var clearCarryFlag = new ClearCarryFlag(registers);
            clearCarryFlag.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.Carry));
        }

        [TestMethod]
        public void UnsetCarryFlagRemainsCleared()
        {
            Assert.IsFalse(registers.Status.HasFlag(Status.Carry));
            var clearCarryFlag = new ClearCarryFlag(registers);
            clearCarryFlag.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.Carry));
        }
    }
}