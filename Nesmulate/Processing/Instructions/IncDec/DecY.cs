namespace Nesmulate.Processing.Instructions.IncDec
{
    public class DecY : Instruction
    {
        public DecY(Registers registers) : base(registers) { }

        public override void Execute()
        {
            Registers.YIndex = Registers.YIndex--;
            Registers.UpdateZeroNegative(Registers.YIndex);
        }
    }
}
