using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Stack
{
    public class TransferXStack : Instruction
    {
        public TransferXStack(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new TransferXStack(registers));
        }
        public override void Execute()
        {
            Registers.StackPointer = Registers.XIndex;
        }
    }
}
