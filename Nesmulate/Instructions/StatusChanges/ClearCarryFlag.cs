using Nesmulate.Enums;

namespace Nesmulate.Instructions.StatusChanges
{
    public class ClearCarryFlag : Instruction
    {
        public ClearCarryFlag(Registers registers) : base(registers)        {        }

        public override void Execute()
        {
            if(Registers.Status.HasFlag(Status.Carry))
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
