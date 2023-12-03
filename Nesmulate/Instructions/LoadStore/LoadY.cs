using Nesmulate.Addressing;

namespace Nesmulate.Instructions.LoadStore
{
    public class LoadY: Instruction
    {
        private AddressResolver addressResolver;

        public LoadY(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            unsafe
            {
                var addressHandle = (byte*)(addressResolver.ResolveAddress());
                byte loadedByte = (byte)*addressHandle;
                Registers.YIndex = loadedByte;
                Registers.UpdateZeroNegative(loadedByte);
            }
        }
    }
}
