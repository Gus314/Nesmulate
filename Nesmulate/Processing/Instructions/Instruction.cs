namespace Nesmulate.Processing.Instructions
{
    public abstract class Instruction
    {
        protected Instruction(Registers registers)
        {
            Registers = registers;
        }

        protected Registers Registers { get; set; }

        public abstract void Execute();
    }
}
