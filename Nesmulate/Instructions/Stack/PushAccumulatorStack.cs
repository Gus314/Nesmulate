namespace Nesmulate.Instructions.Stack
{
    public class PushAccumulatorStack : Instruction
    {
        protected Memory memory;

        public PushAccumulatorStack(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public override void Execute()
        {
            memory.Entries[Registers.StackPointer] = (byte)Registers.Accumulator;
            Registers.StackPointer += 1;
        }
    }
}
