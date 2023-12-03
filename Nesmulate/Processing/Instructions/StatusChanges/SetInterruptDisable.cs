using Nesmulate.Enums;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.StatusChanges
{
    public class SetInterruptDisable : Instruction
    {
        public SetInterruptDisable(Registers registers) : base(registers) { }

        public override void Execute()
        {
            var interruptDisableByte = (byte)Status.InterruptDisable;
            var statusByte = (byte)Registers.Status;
            var setStatusByte = statusByte | interruptDisableByte;
            Registers.Status = (Status)setStatusByte;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new SetInterruptDisable(registers));
        }
    }
}
