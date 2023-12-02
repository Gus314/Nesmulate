using Nesmulate.Instructions;
using Nesmulate.Utilities;

namespace Nesmulate.InstructionReading
{
    public interface IInstructionReader
    {
        public Optional<Instruction> ReadInstruction();
    }
}
