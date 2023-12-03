namespace Nesmulate.Processing.Instructions.System
{
    public class ForceInterrupt : Instruction
    {
        protected Memory memory;

        public ForceInterrupt(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public override void Execute()
        {
            // Push Program Counter onto stack.
            memory.Entries[Registers.StackPointer] = (byte)Registers.ProgramCounter;
            Registers.StackPointer += 1;

            // Push Status onto stack.
            memory.Entries[Registers.StackPointer] = (byte)Registers.Status;
            Registers.StackPointer += 1;

            // Load interrupt vector into PC. (#FFFE, #FFFF)
            var pcLow = memory.Entries[65534]; // TODO: Is this off by one?
            var pcHigh = memory.Entries[65535]; // TODO: Is the ordering correct?

            Registers.ProgramCounter = (ushort)(pcLow | pcHigh << 8);

            // Break flag in status set to 1.
            Registers.Status |= Enums.Status.Break;
        }
    }
}
