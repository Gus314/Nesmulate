using Nesmulate.Enums;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.StatusChanges
{
    public class ClearCarryFlag : Instruction
    {
        public ClearCarryFlag(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new ClearCarryFlag(registers));
        }
        public override void Execute()
        {
            if (Registers.Status.HasFlag(Status.Carry))
            {
                var carryByte = (byte)Status.Carry;
                var clearedCarryByte = ~carryByte;
                var statusByte = (byte)Registers.Status;
                var clearedStatusByte = statusByte & clearedCarryByte;
                Registers.Status = (Status)clearedStatusByte;
            }
        }
    }
}
