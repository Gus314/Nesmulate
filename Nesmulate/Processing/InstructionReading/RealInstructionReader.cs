using Nesmulate.Processing.Instructions;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.InstructionReading
{
    public class RealInstructionReader : IInstructionReader
    {
        private Memory memory;
        private Registers registers;

        public RealInstructionReader(Memory memory, Registers registers)
        {
            this.memory = memory;
            this.registers = registers;
        }

        public Optional<Instruction> Read(byte opcode, byte arg0, byte arg1, byte arg2)
        {
            // TODO: Implement this.
            throw new NotImplementedException();
        }

        Optional<Instruction> IInstructionReader.ReadInstruction()
        {
            var start = registers.ProgramCounter;
            var opcode = memory.Entries[start];
            var arg0 = memory.Entries[start + 1];
            var arg1 = memory.Entries[start + 2];
            var arg2 = memory.Entries[start + 3]; // TODO: What about overflow?

            return Read(opcode, arg0, arg1, arg2);
        }
    }
}
