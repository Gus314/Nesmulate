using Nesmulate.Addressing;

namespace Nesmulate.Instructions.LoadStore
{
    public class StoreY: Instruction
    {
        private Registers registers;
        private AddressResolver addressResolver;

        public StoreY(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            unsafe
            {
                byte* storageLocation = (byte*)addressHandle.AddrOfPinnedObject();
                *storageLocation = registers.YIndex;
                registers.UpdateZeroNegative(registers.YIndex);
            }
        }
    }
}
