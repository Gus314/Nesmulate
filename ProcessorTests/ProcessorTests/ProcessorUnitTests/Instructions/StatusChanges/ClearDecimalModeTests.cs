using Nesmulate;
using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;

namespace NesTests.ProcessorTests.ProcessorUnitTests.Instructions.StatusChanges
{
    [TestClass]
    public class ClearDecimalModeTests
    {
        private Registers registers = null;

        [TestInitialize]
        public void Setup()
        {
            registers = new Registers();
        }


        [TestMethod]
        public void SetDecimalModeIsCleared()
        {
            registers.Status |= Status.DecimalMode;
            Assert.IsTrue(registers.Status.HasFlag(Status.DecimalMode));
            var clearDecimalMode = new ClearDecimalMode(registers);
            clearDecimalMode.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.DecimalMode));
        }

        [TestMethod]
        public void UnsetDecimalModeRemainsCleared()
        {
            Assert.IsFalse(registers.Status.HasFlag(Status.DecimalMode));
            var clearDecimalMode = new ClearDecimalMode(registers);
            clearDecimalMode.Execute();
            Assert.IsFalse(registers.Status.HasFlag(Status.DecimalMode));
        }
    }
}