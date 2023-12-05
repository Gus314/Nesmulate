using Microsoft.VisualStudio.TestTools.UnitTesting.Logging;
using Nesmulate.Audio;
using Nesmulate.Files.iNES;
using Nesmulate.Picture;
using Nesmulate.Processing;
using Nesmulate.Processing.InstructionReading;
using Nesmulate.Utilities;
using System;

namespace Nesmulate
{
    public class Nes
    {
        private CPU cpu;
        private APU apu;
        private PPU ppu;

        public Nes()
        {
            var registers = new Registers();
            var memory = new Memory();
            var file = INesFile.Load();
            if(!file.HasValue)
            {
                NesLogger.Log("Unable to load file.");
            }
            else
            {
                NesLogger.Log("File header loaded.");
                // TODO: Tidy.
                const int CpuPrgRomStart = 0x8000;
                var fileVal = file.Value;
                var memoryIndex = CpuPrgRomStart;
                for(var i = fileVal.PrgRomStart; i <= fileVal.PrgRomEnd; i++)
                {
                    memory.Entries[memoryIndex] = file.Value.Data[i];
                    memoryIndex++;
                }
                NesLogger.Log("File loaded");
            }

            registers.ProgramCounter = 0x8000; // TODO: Should be reset vector.
            var instructionReader = new RealInstructionReader(memory, registers);
            cpu = new CPU(instructionReader);
            cpu.DumpInfo = true; // TODO: Fix thid mess.
            apu = new APU();
            ppu = new PPU();
        }

        private void ExecutionLoop()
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
                ppu.CyclePPU();
                apu.CycleAPU();
                lastCycle = DateTime.Now.Ticks; // Run after not before cycle as cycle may be non-trivial.

                if (cpu.halt)
                {
                    break;
                }
            }
        }

        public void Start()
        {
            ExecutionLoop();
        }
    }
}
