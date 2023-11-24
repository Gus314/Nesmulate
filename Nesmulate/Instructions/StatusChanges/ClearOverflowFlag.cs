using Nesmulate.Enums;

namespace Nesmulate.Instructions.StatusChanges
{
    public class ClearOverflowFlag : Instruction
    {
        public ClearOverflowFlag(Registers registers) : base(registers)        {        }

        public override void Execute()
        {
            if(Registers.Status.HasFlag(Status.Overflow))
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
