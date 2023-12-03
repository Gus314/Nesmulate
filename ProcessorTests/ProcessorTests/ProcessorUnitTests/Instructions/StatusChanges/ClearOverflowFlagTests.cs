using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.StatusChanges
{
    [TestClass]
    public class ClearOverflowFlagTests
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
            registers.Status |= Status.Overflow;
            Assert.IsTrue(registers.Status.HasFlag(Status.Overflow));
            var ClearOverflowFlag = new ClearOverflowFlag(registers);
            ClearOverflowFlag.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.Overflow));
        }

        [TestMethod]
        public void UnsetCarryFlagRemainsCleared()
        {
            Assert.IsFalse(registers.Status.HasFlag(Status.Overflow));
            var ClearOverflowFlag = new ClearOverflowFlag(registers);
            ClearOverflowFlag.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.Overflow));
        }
    }
}