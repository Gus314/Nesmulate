using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.IncDec
{
    public class IncX : Instruction
    {
        public IncX(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new IncX(registers));
        }
        public override void Execute()
        {
            Registers.XIndex = Registers.XIndex++;
            Registers.UpdateZeroNegative(Registers.XIndex);
        }
    }
}
