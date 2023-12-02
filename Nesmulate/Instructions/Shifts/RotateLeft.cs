using Nesmulate.Addressing;
using Nesmulate.Enums;

namespace Nesmulate.Instructions.Shifts
{
    public class RotateLeft : Instruction
    {
        private AddressResolver addressResolver;

        public RotateLeft(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                var hadCarry = Registers.Status.HasFlag(Status.Carry);

                byte* c = (byte*)address.AddrOfPinnedObject();
                var carry = (*c) >= 127; // bit 7 set.
                *c = (byte)(*c << 1);

                if(hadCarry)
                {
                    (*c) |= 1; // Set bit 0.
                }

                Registers.UpdateZeroNegative(*c);

                address.Free();
            }

        }
    }
}
