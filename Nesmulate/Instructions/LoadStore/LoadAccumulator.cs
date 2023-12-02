using Nesmulate.Addressing;

namespace Nesmulate.Instructions.LoadStore
{
    public class LoadAccumulator : Instruction
    {
        private AddressResolver addressResolver;

        public LoadAccumulator(Registers registers, AddressResolver addressResolver): base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            byte loadedByte = (byte) addressHandle.Target;
            Registers.Accumulator = loadedByte;
            Registers.UpdateZeroNegative(loadedByte);
        }
    }
}
