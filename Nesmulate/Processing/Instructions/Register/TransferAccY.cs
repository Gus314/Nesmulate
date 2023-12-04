using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Register
{
    public class TransferAccY : Instruction
    {
        public TransferAccY(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new TransferAccY(registers));
        }
        public override void Execute()
        {
            Registers.YIndex = Registers.Accumulator;
            Registers.UpdateZeroNegative(Registers.YIndex);
        }
    }
}
