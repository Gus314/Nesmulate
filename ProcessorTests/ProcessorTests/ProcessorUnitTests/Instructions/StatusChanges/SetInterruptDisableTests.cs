using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.StatusChanges
{
    [TestClass]
    public class SetInterruptDisableTests
    {
        private Registers registers = null;

        [TestInitialize]
        public void Setup()
        {
            registers = new Registers();
        }


        [TestMethod]
        public void SetInterruptDisableRemainsSet()
        {
            registers.Status &= ~Status.InterruptDisable;
            Assert.IsFalse(registers.Status.HasFlag(Status.InterruptDisable));
            var setInterruptDisable = new SetInterruptDisable(registers);
            setInterruptDisable.Execute();
            Assert.IsTrue(registers.Status.HasFlag(Status.InterruptDisable));
        }

        [TestMethod]
        public void UnsetInterruptDisableIsSet()
        {
            registers.Status |= Status.InterruptDisable;
            Assert.IsTrue(registers.Status.HasFlag(Status.InterruptDisable));
            var setInterruptDisable = new SetInterruptDisable(registers);
            setInterruptDisable.Execute();
            Assert.IsTrue(registers.Status.HasFlag(Status.InterruptDisable));
        }
    }
}