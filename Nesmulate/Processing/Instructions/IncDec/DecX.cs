namespace Nesmulate.Processing.Instructions.IncDec
{
    public class DecX : Instruction
    {
        public DecX(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.XIndex = Registers.XIndex--;
            Registers.UpdateZeroNegative(Registers.XIndex);
        }
    }
}
