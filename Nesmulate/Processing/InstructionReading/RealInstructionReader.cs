using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions;
using Nesmulate.Processing.Instructions.Arithmetic;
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
            var arg2 = memory.Entries[start + 3]; // TODO: What about overflow?

            switch(opcode)
            {
                case 72:
                    var ar = ReadAddressResolver(arg0);
                    if(ar.HasValue)
                    {
                        registers.ProgramCounter += 2;
                        return new Optional<Instruction>(new AddWithCarry(registers, ar.Value));
                    }
                    else
                    {
                        NesLogger.Log("Unable to construct AddWithCarry.");
                        registers.ProgramCounter += 1;
                        return new Optional<Instruction>();
                    }
                case 0xD8:
                    {
                        registers.ProgramCounter += 1;
                        return new Optional<Instruction>(new ClearDecimalMode(registers));
                    }
                default:
                    {
                        // TODO: Implement.
                        NesLogger.Log("RealInstructionReader::ReadInstruction - Unexpected opcode found.");
                        return new Optional<Instruction>();
                    }
            }
        }

        Optional<AddressResolver> ReadAddressResolver(byte b1)
        {
            return new Optional<AddressResolver>();
        }
    }
}
