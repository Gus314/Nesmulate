namespace Nesmulate.Processing.Instructions.Stack
{
    public class TransferStackX : Instruction
    {
        public TransferStackX(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.XIndex = Registers.StackPointer;
            Registers.UpdateZeroNegative(Registers.XIndex);
        }
    }
}
