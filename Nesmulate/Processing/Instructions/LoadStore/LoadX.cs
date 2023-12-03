using Nesmulate.Processing.Addressing;

namespace Nesmulate.Processing.Instructions.LoadStore
{
    public class LoadX : Instruction
    {
        private AddressResolver addressResolver;

        public LoadX(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            unsafe
            {
                var addressHandle = (byte*)addressResolver.ResolveAddress();
                byte loadedByte = *addressHandle;
                Registers.XIndex = loadedByte;
                Registers.UpdateZeroNegative(loadedByte);
            }
        }
    }
}
