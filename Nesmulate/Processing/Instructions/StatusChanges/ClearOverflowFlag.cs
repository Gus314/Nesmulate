using Nesmulate.Enums;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.StatusChanges
{
    public class ClearOverflowFlag : Instruction
    {
        public ClearOverflowFlag(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new ClearOverflowFlag(registers));
        }
        public override void Execute()
        {
            if (Registers.Status.HasFlag(Status.Overflow))
            {
                var carryByte = (byte)Status.Overflow;
                var clearedCarryByte = ~carryByte;
                var statusByte = (byte)Registers.Status;
                var clearedStatusByte = statusByte & clearedCarryByte;
                Registers.Status = (Status)clearedStatusByte;
            }
        }
    }
}
