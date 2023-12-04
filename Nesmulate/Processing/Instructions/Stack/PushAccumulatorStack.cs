using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Stack
{
    public class PushAccumulatorStack : Instruction
    {
        protected Memory memory;

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new PushAccumulatorStack(registers, memory));
        }
        public PushAccumulatorStack(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public override void Execute()
        {
            memory.Entries[Registers.StackPointer] = Registers.Accumulator;
            Registers.StackPointer += 1;
        }
    }
}
