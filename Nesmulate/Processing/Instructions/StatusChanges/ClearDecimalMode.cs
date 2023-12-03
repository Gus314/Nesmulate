using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.Arithmetic;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.StatusChanges
{
    public class ClearDecimalMode : Instruction
    {
        public ClearDecimalMode(Registers registers) : base(registers) { }

        public override void Execute()
        {
            if (Registers.Status.HasFlag(Status.DecimalMode))
            {
                var DecimalModeByte = (byte)Status.DecimalMode;
                var clearedDecimalModeByte = ~DecimalModeByte;
                var statusByte = (byte)Registers.Status;
                var clearedStatusByte = statusByte & clearedDecimalModeByte;
                Registers.Status = (Status)clearedStatusByte;
            }
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new ClearDecimalMode(registers));
        }
    }
}
