using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.System
{
    public class NoOp : Instruction
    {
        public NoOp(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new NoOp(registers));
        }
        public override void Execute()
        {
            ; // Do nothing.
        }
    }
}
