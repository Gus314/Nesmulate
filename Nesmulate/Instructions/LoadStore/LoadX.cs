using Nesmulate.Addressing;

namespace Nesmulate.Instructions.LoadStore
{
    public class LoadX: Instruction
    {
        private AddressResolver addressResolver;

        public LoadX(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            byte loadedByte = (byte)addressHandle.Target;
            Registers.XIndex = loadedByte;
            Registers.UpdateZeroNegative(loadedByte);
        }
    }
}
