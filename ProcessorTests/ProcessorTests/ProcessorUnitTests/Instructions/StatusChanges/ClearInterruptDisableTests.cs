using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.StatusChanges
{
    [TestClass]
    public class ClearInterruptDisableTests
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
            registers.Status |= Status.InterruptDisable;
            Assert.IsTrue(registers.Status.HasFlag(Status.InterruptDisable));
            var clearInterruptDisable = new ClearInterruptDisable(registers);
            clearInterruptDisable.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.InterruptDisable));
        }

        [TestMethod]
        public void UnsetCarryFlagRemainsCleared()
        {
            Assert.IsFalse(registers.Status.HasFlag(Status.InterruptDisable));
            var clearInterruptDisable = new ClearInterruptDisable(registers);
            clearInterruptDisable.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.InterruptDisable));
        }
    }
}