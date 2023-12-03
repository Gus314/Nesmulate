using Nesmulate.Audio;
using Nesmulate.Picture;
using Nesmulate.Processing;
using Nesmulate.Processing.InstructionReading;

namespace Nesmulate
{
    public class Nes
    {
        private CPU cpu;
        private APU apu;
        private PPU ppu;
        // TODO: Add file.

        public Nes()
        {
            var registers = new Registers();
            var memory = new Memory();
            var instructionReader = new RealInstructionReader(memory, registers);
            cpu = new CPU(instructionReader);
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
