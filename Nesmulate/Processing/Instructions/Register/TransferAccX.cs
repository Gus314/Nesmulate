using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferAccX : Instruction
    {
        public TransferAccX(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new TransferAccX(registers));
        }
        public override void Execute()
        {
            Registers.XIndex = Registers.Accumulator;
            Registers.UpdateZeroNegative(Registers.XIndex);
        }
    }
}
