namespace Nesmulate.Processing.Instructions.Stack
{
    public class PushStatusStack : Instruction
    {
        protected Memory memory;

        public PushStatusStack(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public override void Execute()
        {
            memory.Entries[Registers.StackPointer] = (byte)Registers.Status;
            Registers.StackPointer += 1;
        }
    }
}
