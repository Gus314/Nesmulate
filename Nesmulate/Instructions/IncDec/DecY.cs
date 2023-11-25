namespace Nesmulate.Instructions.IncDec
{
    public class DecY : Instruction
    {
        private Registers registers;

        public DecY(Registers registers) : base(registers) { }

        public override void Execute()
        {
            registers.YIndex = registers.YIndex--;
            registers.UpdateZeroNegative(registers.YIndex);
        }
    }
}
