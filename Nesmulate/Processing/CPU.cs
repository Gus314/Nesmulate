using Microsoft.VisualStudio.TestTools.UnitTesting.Logging;
using Nesmulate.Processing.InstructionReading;
using Nesmulate.Utilities;

namespace Nesmulate.Processing
{
    public class CPU
    {
        private IInstructionReader instructionReader;
        public Registers Registers { get; set; }
        public Memory Memory { get; set; }
        public bool DumpInfo { get; set; }

        public CPU(IInstructionReader instructionReader)
        {
            Registers = new Registers();
            Memory = new Memory();
            this.instructionReader = instructionReader;
        }

        public CPU()
        {
            // TODO: Only used for testing, fix this mess.
            Registers = new Registers();
            Memory = new Memory();
            instructionReader = new TestInstructionReader();
        }

        public void InitialiseMemory(Dictionary<int, byte> memoryValues)
        {
            foreach (var address in memoryValues.Keys)
            {
                Memory.Entries[address] = memoryValues[address];
            }
        }

        public void Start()
        {
            // Load reset vector.
            var upperPC = Memory.Entries[0xFFFD];
            var lowerPC = Memory.Entries[0xFFFC];
            Registers.ProgramCounter = (ushort)(upperPC << 8 | lowerPC);

            ExecutionLoop();
        }


        private void ExecutionLoop()
        {
            var desiredFps = 30; // TODO: What about emulator slow-down?

            // TODO: Determine speed and read up on this.
            while (true)
            {
                Thread.Sleep(1000 / desiredFps); // TODO: Remove this.
                var nextInstruction = instructionReader.ReadInstruction();

                if (nextInstruction.HasValue)
                {
                    // TODO: Use number of cycles.
                    nextInstruction.Value.Execute();
                    if (DumpInfo)
                    {
                        NesLogger.Log("Instruction executed.");
                        // TODO: Remove register logging comment.
                        //NesLogger.Log(Registers.ToString());
                    }
                }
                else
                {
                    // TODO: Read up on expected behaviour.
                    NesLogger.Log("Unable to read next instruction. Terminating");
                    break;
                }
            }
        }
    }
}
