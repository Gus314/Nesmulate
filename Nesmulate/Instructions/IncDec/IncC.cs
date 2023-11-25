using Nesmulate.Addressing;

namespace Nesmulate.Instructions.IncDec
{
    public class IncC : Instruction
    {
        private Registers registers;
        private AddressResolver addressResolver;

        public IncC(Registers registers, AddressResolver addressResolver) : base(registers) 
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                (*c)++;
                registers.UpdateZeroNegative(*c);
            }
        }
    }
}
