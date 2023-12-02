using Nesmulate.Addressing;

namespace Nesmulate.Instructions.IncDec
{
    public class LogicalBit : Instruction
    {
        private AddressResolver addressResolver;

        public LogicalBit(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                byte a = 0xFF;
                byte result = (byte) ((*c) & a);                
                Registers.UpdateZeroNegative(result);
            }
        }
    }
}
