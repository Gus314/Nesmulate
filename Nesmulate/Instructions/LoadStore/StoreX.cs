using Nesmulate.Addressing;

namespace Nesmulate.Instructions.LoadStore
{
    public class StoreX : Instruction
    {
        private Registers registers;
        private AddressResolver addressResolver;

        public StoreX(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            unsafe
            {
                byte* storageLocation = (byte*)addressHandle.AddrOfPinnedObject();
                *storageLocation = registers.XIndex;
                registers.UpdateZeroNegative(registers.XIndex);
            }
        }
    }
}
