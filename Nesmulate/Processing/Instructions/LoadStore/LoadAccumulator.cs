using Nesmulate.Processing.Addressing;

namespace Nesmulate.Processing.Instructions.LoadStore
{
    public class LoadAccumulator : Instruction
    {
        private AddressResolver addressResolver;

        public LoadAccumulator(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            unsafe
            {
                var addressHandle = (byte*)addressResolver.ResolveAddress();
                byte loadedByte = *addressHandle;
                Registers.Accumulator = loadedByte;
                Registers.UpdateZeroNegative(loadedByte);
            }
        }
    }
}
