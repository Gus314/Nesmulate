using Nesmulate.Addressing;

namespace Nesmulate.Instructions.LoadStore
{
    public class LoadY: Instruction
    {
        private Registers registers;
        private AddressResolver addressResolver;

        public LoadY(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            byte loadedByte = (byte)addressHandle.Target;
            registers.YIndex = loadedByte;
            registers.UpdateZeroNegative(loadedByte);
        }
    }
}
