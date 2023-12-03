using Nesmulate.Enums;

namespace Nesmulate.Processing.Instructions.Stack
{
    public class PullStackStatus : Instruction
    {
        protected Memory memory;

        public PullStackStatus(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public override void Execute()
        {
            // TODO: Overflow and underflow of stack instructions.
            Registers.Status = (Status)memory.Entries[Registers.StackPointer];
            Registers.StackPointer -= 1;
        }
    }
}
