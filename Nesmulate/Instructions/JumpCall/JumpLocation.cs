using Nesmulate.Addressing;

namespace Nesmulate.Instructions.JumpCall
{
    public class JumpLocation : Instruction
    {
        // TODO: Check real-world C502 bug.

        private AddressResolver addressResolver;

        public JumpLocation(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                Registers.ProgramCounter = *c; // TODO: Need a way of retrieving C502 memory address?
                address.Free();
            }
        }
    }
}
