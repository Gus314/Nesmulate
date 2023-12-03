using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions;
using Nesmulate.Processing.Instructions.Arithmetic;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Processing.Instructions.StatusChanges;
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

        Optional<Instruction> IInstructionReader.ReadInstruction()
        {
            var start = registers.ProgramCounter;
            var opcode = memory.Entries[start];
            var arg0 = memory.Entries[start + 1];
            var arg1 = memory.Entries[start + 2];
 
            // TODO: Cycle count per instruction..
            switch(opcode)
            {
                // Note: Multiple opcodes depending on address mode.
                case 72:
                    {
                        return AddWithCarry.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                    }
                case 0xD8:
                    {
                        return ClearDecimalMode.BuildFromBytes(registers);
                    }
                case 120:
                    {
                        return SetInterruptDisable.BuildFromBytes(registers);
                    }
                case 173:
                    {
                        return LoadAccumulator.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                    }
                default:
                    {
                        // TODO: Implement.
                        NesLogger.Log("RealInstructionReader::ReadInstruction - Unexpected opcode found.");
                        return new Optional<Instruction>();
                    }
            }
        }
    }
}
