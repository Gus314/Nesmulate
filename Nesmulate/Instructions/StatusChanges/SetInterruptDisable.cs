using Nesmulate.Enums;

namespace Nesmulate.Instructions.StatusChanges
{
    public class SetInterruptDisable : Instruction
    {
        public SetInterruptDisable(Registers registers) : base(registers)        {        }

        public override void Execute()
        {
            var interruptDisableByte = (byte)Status.InterruptDisable;
            var statusByte = (byte)Registers.Status;
            var setStatusByte = statusByte | interruptDisableByte;
            Registers.Status = (Status)setStatusByte;
        }
    }
}
