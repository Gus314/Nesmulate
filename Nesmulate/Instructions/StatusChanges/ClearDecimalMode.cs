using Nesmulate.Enums;

namespace Nesmulate.Instructions.StatusChanges
{
    public class ClearDecimalMode : Instruction
    {
        public ClearDecimalMode(Registers registers) : base(registers)        {        }

        public override void Execute()
        {
            if(Registers.Status.HasFlag(Status.DecimalMode))
            {
                var DecimalModeByte = (byte)Status.DecimalMode;
                var clearedDecimalModeByte = ~DecimalModeByte;
                var statusByte = (byte)Registers.Status;
                var clearedStatusByte = statusByte & clearedDecimalModeByte;
                Registers.Status = (Status)clearedStatusByte;
            }
        }
    }
}
