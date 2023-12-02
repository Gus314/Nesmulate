using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Instructions.StatusChanges;

namespace ProcessorTests.ProcessorUnitTests.Instructions.StatusChanges
{
    [TestClass]
    public class SetCarryFlagTests
    {
        private Registers registers = null;

        [TestInitialize]
        public void Setup()
        {
            registers = new Registers();
        }


        [TestMethod]
        public void SetCarryFlagRemainsSet()
        {
            registers.Status &= ~Status.Carry;
            Assert.IsFalse(registers.Status.HasFlag(Status.Carry));
            var setCarryFlag = new SetCarryFlag(registers);
            setCarryFlag.Execute();
            Assert.IsTrue(registers.Status.HasFlag(Status.Carry));
        }

        [TestMethod]
        public void UnsetCarryFlagIsSet()
        {
            registers.Status |= Status.Carry;
            Assert.IsTrue(registers.Status.HasFlag(Status.Carry));
            var setCarryFlag = new SetCarryFlag(registers);
            setCarryFlag.Execute();
            Assert.IsTrue(registers.Status.HasFlag(Status.Carry));
        }
    }
}