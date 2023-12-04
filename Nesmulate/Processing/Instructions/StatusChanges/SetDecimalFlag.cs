using Nesmulate.Enums;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.StatusChanges
{
    public class SetDecimalFlag : Instruction
    {
        public SetDecimalFlag(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new SetDecimalFlag(registers));
        }
        public override void Execute()
        {
            var decimalModeByte = (byte)Status.DecimalMode;
            var statusByte = (byte)Registers.Status;
            var setStatusByte = statusByte | decimalModeByte;
            Registers.Status = (Status)setStatusByte;
        }
    }
}
