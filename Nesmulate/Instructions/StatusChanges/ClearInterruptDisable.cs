using Nesmulate.Enums;

namespace Nesmulate.Instructions.StatusChanges
{
    public class ClearInterruptDisable : Instruction
    {
        public ClearInterruptDisable(Registers registers) : base(registers)        {        }

        public override void Execute()
        {
            if(Registers.Status.HasFlag(Status.InterruptDisable))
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
