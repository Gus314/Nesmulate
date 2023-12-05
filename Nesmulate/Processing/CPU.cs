using Microsoft.VisualStudio.TestTools.UnitTesting.Logging;
using Microsoft.Win32;
using Nesmulate.Processing.InstructionReading;
using Nesmulate.Utilities;
using System;
using System.Data;

namespace Nesmulate.Processing
{
    public class CPU
    {
        private IInstructionReader instructionReader;
        public Registers Registers { get; set; }
        public Memory Memory { get; set; }
        public bool DumpInfo { get; set; }
        private int cyclesToWait = 0;
        public bool halt = false;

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

        private void CycleCPU()
        {
            if(cyclesToWait > 0)
            {
                cyclesToWait--;
                return;
            }

            // TODO This feels messy but saves a great deal of time.
            var start = Registers.ProgramCounter;
            var opcode = Memory.Entries[start];
            // If byte 3 has just been incremented, a page has been crossed. This will occur if the first (e.g. lower half of
            // start+1 is 00. // TODO: Check.
            var next = start++;
            // Note: Assuming little endian.
            var pageCrossed = (byte)next == 0;

            var nextInstruction = instructionReader.ReadInstruction();

            if (nextInstruction.HasValue)
            {
                // TODO: Note that this performs the instruction then waits, rather than waiting until it should finish.
                nextInstruction.Value.UpdateCycleCount(opcode, pageCrossed);
                cyclesToWait = nextInstruction.Value.NumberOfCycles;
                nextInstruction.Value.Execute();
                if (DumpInfo)
                {
                    NesLogger.Log("Instruction executed.");
                }
            }
            else
            {
                // TODO: Read up on expected behaviour.
                NesLogger.Log("Unable to read next instruction. Terminating");
                halt = true;
            }
        }

        private void ExecutionLoop()
        {
            var lastCycle = DateTime.Now.Ticks;

            // TODO: Determine speed and read up on this.
            while (true)
            {
                var clockSpeed = 21.477272e6; // NTSC MHZ.
                var timeDelta = (1.0 / clockSpeed);
                var tps = TimeSpan.TicksPerSecond;
                var tickWait = (long) (timeDelta * tps);

                var nextCycle = DateTime.Now.Ticks > (lastCycle + tickWait);
                if(!nextCycle)
                {
                    continue;
                }

                CycleCPU();
                lastCycle = DateTime.Now.Ticks; // Run after not before cycle as cycle may be non-trivial.

                if(halt)
                {
                    break;
                }
            }
        }
    }
}
