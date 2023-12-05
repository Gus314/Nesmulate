using Nesmulate.Processing;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.InstructionReading;
using Nesmulate.Processing.Instructions.Arithmetic;

namespace NesTests.ProcessorTests.ProcessorIntegrationTests
{
    [TestClass]
    public class ProcessorIntegrationTests
    {
        private void ExecutionLoop(CPU cpu)
        {
            // Load reset vector.
            var upperPC = cpu.Memory.Entries[0xFFFD];
            var lowerPC = cpu.Memory.Entries[0xFFFC];
            cpu.Registers.ProgramCounter = (ushort)(upperPC << 8 | lowerPC);

            var lastCycle = DateTime.Now.Ticks;

            // TODO: Determine speed and read up on this.
            while (true)
            {
                var clockSpeed = 21.477272e6; // NTSC MHZ.
                var timeDelta = (1.0 / clockSpeed);
                var tps = TimeSpan.TicksPerSecond;
                var tickWait = (long)(timeDelta * tps);

                var nextCycle = DateTime.Now.Ticks > (lastCycle + tickWait);
                if (!nextCycle)
                {
                    continue;
                }

                cpu.CycleCPU();
                lastCycle = DateTime.Now.Ticks; // Run after not before cycle as cycle may be non-trivial.

                if (cpu.halt)
                {
                    break;
                }
            }
        }

        [TestMethod]
        public void StartupTest()
        {
            var instructionReader = new TestInstructionReader();

            var cpu = new CPU(instructionReader);
            // Set reset vector.
            cpu.Memory.Entries[0xFFFD] = 0;
            cpu.Memory.Entries[0xFFFC] = 0;

            // Set memory.
            cpu.Memory.Entries[100] = 3;
            cpu.Memory.Entries[200] = 5;

            // Add 1.
            var ar1 = new AbsoluteAddressing(100, cpu.Memory);
            var add1 = new AddWithCarry(cpu.Registers, ar1);
            instructionReader.AddInstruction(add1);

            // Add 2.
            var ar2 = new AbsoluteAddressing(200, cpu.Memory);
            var add2 = new AddWithCarry(cpu.Registers, ar2);
            instructionReader.AddInstruction(add2);

            cpu.DumpInfo = true;
            ExecutionLoop(cpu);
        }
    }
}
