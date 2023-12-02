using Nesmulate.Addressing;

namespace Nesmulate.Instructions.IncDec
{
    public class LogicalOr : Instruction
    {
        private AddressResolver addressResolver;

        public LogicalOr(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                Registers.Accumulator = (byte)(Registers.Accumulator | (*c));
                Registers.UpdateZeroNegative(Registers.Accumulator);
            }
        }
    }
}
