using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.IncDec
{
    public class IncY : Instruction
    {
        public IncY(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new IncY(registers));
        }
        public override void Execute()
        {
            Registers.YIndex = Registers.YIndex++;
            Registers.UpdateZeroNegative(Registers.YIndex);
        }
    }
}
