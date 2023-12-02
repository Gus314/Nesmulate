using Nesmulate.Addressing;

namespace Nesmulate.Instructions.JumpCall
{
    public class JumpSubroutine : Instruction
    {
        private AddressResolver addressResolver;
        private Memory memory;

        public JumpSubroutine(Registers registers, AddressResolver addressResolver, Memory memory) : base(registers)
        {
            this.addressResolver = addressResolver;
            this.memory = memory;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                var returnAddress = Registers.ProgramCounter - 1; // TODO: What about underflow?

                // Push address-1 of return point onto stack.
                memory.Entries[Registers.StackPointer] = (byte) returnAddress;
                Registers.StackPointer += 1;


                Registers.ProgramCounter = *c; // TODO: Need a way of retrieving C502 memory address?
                address.Free();
            }
        }
    }
}
