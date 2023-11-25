namespace Nesmulate.Instructions.IncDec
{
    public class IncX: Instruction
    {
        private Registers registers;

        public IncX(Registers registers, ) : base(registers){}

        public override void Execute()
        {
            registers.XIndex = registers.XIndex++;
            registers.UpdateZeroNegative(registers.XIndex);
        }
    }
}
