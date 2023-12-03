using Nesmulate.Enums;

namespace Nesmulate.Processing.Instructions.System
{
    public class ReturnFromInterrupt : Instruction
    {
        protected Memory memory;

        public ReturnFromInterrupt(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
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
