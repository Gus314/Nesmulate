using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferXAcc : Instruction
    {
        public TransferXAcc(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new TransferXAcc(registers));
        }
        public override void Execute()
        {
            Registers.Accumulator = Registers.XIndex;
            Registers.UpdateZeroNegative(Registers.Accumulator);
        }
    }
}
