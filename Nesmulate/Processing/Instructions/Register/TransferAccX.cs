namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferAccX : Instruction
    {
        public TransferAccX(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.XIndex = Registers.Accumulator;
            Registers.UpdateZeroNegative(Registers.XIndex);
        }
    }
}
