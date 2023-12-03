namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferYAcc : Instruction
    {
        public TransferYAcc(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.Accumulator = Registers.YIndex;
            Registers.UpdateZeroNegative(Registers.Accumulator);
        }
    }
}
