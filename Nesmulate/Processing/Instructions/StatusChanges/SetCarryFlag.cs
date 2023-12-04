using Nesmulate.Enums;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.StatusChanges
{
    public class SetCarryFlag : Instruction
    {
        public SetCarryFlag(Registers registers) : base(registers) { }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new SetCarryFlag(registers));
        }
        public override void Execute()
        {
            var carryByte = (byte)Status.Carry;
            var statusByte = (byte)Registers.Status;
            var setStatusByte = statusByte | carryByte;
            Registers.Status = (Status)setStatusByte;
        }
    }
}
