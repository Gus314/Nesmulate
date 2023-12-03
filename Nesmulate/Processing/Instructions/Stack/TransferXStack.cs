namespace Nesmulate.Processing.Instructions.Stack
{
    public class TransferXStack : Instruction
    {
        public TransferXStack(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.StackPointer = Registers.XIndex;
        }
    }
}
