using Nesmulate.Enums;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.StatusChanges
{
    public class ClearInterruptDisable : Instruction
    {
        public ClearInterruptDisable(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new ClearInterruptDisable(registers));
        }
        public override void Execute()
        {
            if (Registers.Status.HasFlag(Status.InterruptDisable))
            {
                var carryByte = (byte)Status.InterruptDisable;
                var clearedCarryByte = ~carryByte;
                var statusByte = (byte)Registers.Status;
                var clearedStatusByte = statusByte & clearedCarryByte;
                Registers.Status = (Status)clearedStatusByte;
            }
        }
    }
}
