namespace Nesmulate.Instructions.IncDec
{
    public class DecX : Instruction
    {
        private Registers registers;

        public DecX(Registers registers) : base(registers) { }

        public override void Execute()
        {
            registers.XIndex = registers.XIndex--;
            registers.UpdateZeroNegative(registers.XIndex);
        }
    }
}
