using Nesmulate.Enums;

namespace Nesmulate.Instructions.StatusChanges
{
    public class SetDecimalFlag : Instruction
    {
        public SetDecimalFlag(Registers registers) : base(registers)        {        }

        public override void Execute()
        {
            var decimalModeByte = (byte)Status.DecimalMode;
            var statusByte = (byte)Registers.Status;
            var setStatusByte = statusByte | decimalModeByte;
            Registers.Status = (Status)setStatusByte;
        }
    }
}
