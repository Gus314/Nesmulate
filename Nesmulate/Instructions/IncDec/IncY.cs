namespace Nesmulate.Instructions.IncDec
{
    public class IncY : Instruction
    {
        private Registers registers;

        public IncY(Registers registers) : base(registers) { }

        public override void Execute()
        {
            registers.YIndex = registers.YIndex++;
            registers.UpdateZeroNegative(registers.YIndex);
        }
    }
}
