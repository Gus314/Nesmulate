namespace Nesmulate.Processing.Instructions.IncDec
{
    public class IncY : Instruction
    {
        public IncY(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.YIndex = Registers.YIndex++;
            Registers.UpdateZeroNegative(Registers.YIndex);
        }
    }
}
