namespace Nesmulate.Processing.Instructions.IncDec
{
    public class IncX : Instruction
    {
        public IncX(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.XIndex = Registers.XIndex++;
            Registers.UpdateZeroNegative(Registers.XIndex);
        }
    }
}
