using Nesmulate.Processing.Addressing;

namespace Nesmulate.Processing.Instructions.LoadStore
{
    public class StoreX : Instruction
    {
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
                byte* storageLocation = (byte*)addressHandle;
                *storageLocation = Registers.XIndex;
            }
        }
    }
}
