using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.JumpCall
{
    public class ReturnSubroutine : Instruction
    {
        private Memory memory;

        public ReturnSubroutine(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new ReturnSubroutine(registers, memory));
        }

        public override void Execute()
        {
            unsafe
            {
                var returnAddress = Registers.ProgramCounter - 1; // TODO: What about underflow?

                // Pull address-1 of return point from stack.
                memory.Entries[Registers.StackPointer] = (byte)returnAddress;

                Registers.ProgramCounter = memory.Entries[Registers.StackPointer];
                Registers.StackPointer -= 1;
            }
        }
    }
}
