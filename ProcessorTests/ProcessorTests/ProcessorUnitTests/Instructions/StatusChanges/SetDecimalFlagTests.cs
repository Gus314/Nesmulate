using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.StatusChanges
{
    [TestClass]
    public class SetDecimalFlagTests
    {
        private Registers registers = null;

        [TestInitialize]
        public void Setup()
        {
            registers = new Registers();
        }


        [TestMethod]
        public void SetDecimalFlagRemainsSet()
        {
            registers.Status &= ~Status.DecimalMode;
            Assert.IsFalse(registers.Status.HasFlag(Status.DecimalMode));
            var setDecimalFlag = new SetDecimalFlag(registers);
            setDecimalFlag.Execute();
            Assert.IsTrue(registers.Status.HasFlag(Status.DecimalMode));
        }

        [TestMethod]
        public void UnsetDecimalFlagIsSet()
        {
            registers.Status |= Status.DecimalMode;
            Assert.IsTrue(registers.Status.HasFlag(Status.DecimalMode));
            var setDecimalFlag = new SetDecimalFlag(registers);
            setDecimalFlag.Execute();
            Assert.IsTrue(registers.Status.HasFlag(Status.DecimalMode));
        }
    }
}