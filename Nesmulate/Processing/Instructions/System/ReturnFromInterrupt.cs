using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.System
{
    public class ReturnFromInterrupt : Instruction
    {
        protected Memory memory;

        public ReturnFromInterrupt(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new ReturnFromInterrupt(registers, memory));
        }
        public override void Execute()
        {
            // Pull Status from stack.
            Registers.Status = (Status)memory.Entries[Registers.StackPointer];
            Registers.StackPointer -= 1; // TODO: What about underflow?

            // Pull Program Counter from stack.
            Registers.ProgramCounter = memory.Entries[Registers.StackPointer];
            Registers.StackPointer -= 1; // TODO: What about underflow?
        }
    }
}
