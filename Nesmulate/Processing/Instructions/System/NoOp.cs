namespace Nesmulate.Processing.Instructions.System
{
    public class NoOp : Instruction
    {
        public NoOp(Registers registers) : base(registers) { }

        public override void Execute()
        {
            ; // Do nothing.
        }
    }
}
