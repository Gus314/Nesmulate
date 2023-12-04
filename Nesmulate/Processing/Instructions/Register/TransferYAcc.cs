using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferYAcc : Instruction
    {
        public TransferYAcc(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new TransferYAcc(registers));
        }
        public override void Execute()
        {
            Registers.Accumulator = Registers.YIndex;
            Registers.UpdateZeroNegative(Registers.Accumulator);
        }
    }
}
