using Nesmulate.Enums;

namespace Nesmulate.Instructions.StatusChanges
{
    public class SetCarryFlag : Instruction
    {
        public SetCarryFlag(Registers registers) : base(registers)        {        }

        public override void Execute()
        {
            var carryByte = (byte)Status.Carry;
            var statusByte = (byte)Registers.Status;
            var setStatusByte = statusByte | carryByte;
            Registers.Status = (Status)setStatusByte;
        }
    }
}
