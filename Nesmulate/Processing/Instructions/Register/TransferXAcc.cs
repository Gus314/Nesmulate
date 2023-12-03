namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferXAcc : Instruction
    {
        public TransferXAcc(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.Accumulator = Registers.XIndex;
            Registers.UpdateZeroNegative(Registers.Accumulator);
        }
    }
}
