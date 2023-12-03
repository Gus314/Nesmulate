using Nesmulate.Processing.Instructions;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.InstructionReading
{
    public class TestInstructionReader : IInstructionReader
    {
        private IList<Instruction> instructions = new List<Instruction>();

        // TODO: Fix this mess..
        private int index = 0;

        public void AddInstruction(Instruction instruction)
        {
            instructions.Add(instruction);
        }

        Optional<Instruction> IInstructionReader.ReadInstruction()
        {
            if (index < instructions.Count)
            {
                return new Optional<Instruction>(instructions[index++]);
            }
            else
            {
                Console.WriteLine("Reached end of instructions");
                return new Optional<Instruction>();
            }
        }
    }
}
