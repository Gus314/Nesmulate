using Nesmulate.Enums;
using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Stack
{
    public class PullStackStatus : Instruction
    {
        protected Memory memory;

        public PullStackStatus(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new PullStackStatus(registers, memory));
        }
        public override void Execute()
        {
            // TODO: Overflow and underflow of stack instructions.
            Registers.Status = (Status)memory.Entries[Registers.StackPointer];
            Registers.StackPointer -= 1;
        }
    }
}
