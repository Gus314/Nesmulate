namespace Nesmulate.Processing.Instructions.Stack
{
    public class PullStackAccumulator : Instruction
    {
        protected Memory memory;

        public PullStackAccumulator(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public override void Execute()
        {
            // TODO: Overflow and underflow of stack instructions.
            Registers.Accumulator = memory.Entries[Registers.StackPointer];
            Registers.StackPointer -= 1;
            Registers.UpdateZeroNegative(Registers.Accumulator);
        }
    }
}
