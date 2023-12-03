using Microsoft.VisualStudio.TestTools.UnitTesting.Logging;
using Nesmulate.Audio;
using Nesmulate.Files.iNES;
using Nesmulate.Picture;
using Nesmulate.Processing;
using Nesmulate.Processing.InstructionReading;
using Nesmulate.Utilities;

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

        public void Start()
        {
            // TODO: Initialise memory.
            cpu.Start();
        }
    }
}
