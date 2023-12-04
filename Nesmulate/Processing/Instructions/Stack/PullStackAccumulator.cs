using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Stack
{
    public class PullStackAccumulator : Instruction
    {
        protected Memory memory;

        public PullStackAccumulator(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new PullStackAccumulator(registers, memory));
        }
        public override void Execute()
        {
            // TODO: Overflow and underflow of stack instructions.
            Registers.Accumulator = memory.Entries[Registers.StackPointer];
            Registers.StackPointer -= 1;
            Registers.UpdateZeroNegative(Registers.Accumulator);
        }
    }
}
