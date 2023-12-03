using Nesmulate.Processing.Addressing;

namespace Nesmulate.Processing.Instructions.IncDec
{
    public class IncC : Instruction
    {
        private AddressResolver addressResolver;

        public IncC(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;
                (*c)++;
                Registers.UpdateZeroNegative(*c);

            }
        }
    }
}
