namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferAccY : Instruction
    {
        public TransferAccY(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.YIndex = Registers.Accumulator;
            Registers.UpdateZeroNegative(Registers.YIndex);
        }
    }
}
