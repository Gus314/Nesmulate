using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Stack
{
    public class TransferStackX : Instruction
    {
        public TransferStackX(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new TransferStackX(registers));
        }
        public override void Execute()
        {
            Registers.XIndex = Registers.StackPointer;
            Registers.UpdateZeroNegative(Registers.XIndex);
        }
    }
}
