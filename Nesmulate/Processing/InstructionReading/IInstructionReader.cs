using Nesmulate.Processing.Instructions;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.InstructionReading
{
    public interface IInstructionReader
    {
        public Optional<Instruction> ReadInstruction();
    }
}
