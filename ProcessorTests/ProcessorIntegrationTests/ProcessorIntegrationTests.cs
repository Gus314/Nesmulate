using Nesmulate;
using Nesmulate.InstructionReading;
using Nesmulate.Instructions.StatusChanges;

namespace ProcessorTests.ProcessorIntegrationTests
{
    [TestClass]
    public class ProcessorIntegrationTests
    {
        [TestMethod]
        public void StartupTest()
        {
            var instructionReader = new TestInstructionReader();

            var cpu = new CPU(instructionReader);
            // Set reset vector.
            cpu.Memory.Entries[0xFFFD] = 0;
            cpu.Memory.Entries[0xFFFC] = 0;

            instructionReader.AddInstruction(new SetCarryFlag(cpu.Registers));
            instructionReader.AddInstruction(new ClearCarryFlag(cpu.Registers));

            cpu.DumpInfo = true;
            cpu.Start();
        }
    }
}
