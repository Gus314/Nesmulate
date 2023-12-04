using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Stack
{
    public class PushStatusStack : Instruction
    {
        protected Memory memory;

        public PushStatusStack(Registers registers, Memory memory) : base(registers)
        {
            this.memory = memory;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new PushStatusStack(registers, memory));
        }
        public override void Execute()
        {
            memory.Entries[Registers.StackPointer] = (byte)Registers.Status;
            Registers.StackPointer += 1;
        }
    }
}
