using Nesmulate.Addressing;

namespace Nesmulate.Instructions.LoadStore
{
    public class LoadAccumulator : Instruction
    {
        private Registers registers;
        private AddressResolver addressResolver;

        public LoadAccumulator(Registers registers, AddressResolver addressResolver): base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            byte loadedByte = (byte) addressHandle.Target;
            registers.Accumulator = loadedByte;
            registers.UpdateZeroNegative(loadedByte);
        }
    }
}
