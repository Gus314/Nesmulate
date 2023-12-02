using Nesmulate.Addressing;
using Nesmulate.Enums;

namespace Nesmulate.Instructions.Shifts
{
    public class RotateRight : Instruction
    {
        private AddressResolver addressResolver;

        public RotateRight(Registers registers, AddressResolver addressResolver) : base(registers)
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
                var carry = (*c) % 2 == 1; // bit 0 set.
                *c = (byte)(*c >> 1);

                if (hadCarry)
                {
                    (*c) |= 127; // Set bit 7.
                }

                Registers.UpdateZeroNegative(*c);

                address.Free();
            }

        }
    }
}
