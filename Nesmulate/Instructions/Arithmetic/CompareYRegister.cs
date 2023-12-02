using Nesmulate.Addressing;
using Nesmulate.Enums;

namespace Nesmulate.Instructions.IncDec
{
    public class CompareYRegister : Instruction
    {
        private AddressResolver addressResolver;

        public CompareYRegister(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();

                var equal = Registers.YIndex == (*c);
                var greaterThan = Registers.YIndex > (*c);

                var setCarry = greaterThan;
                var setZero = equal;
                var oldStatus = Registers.Status;
                if (setCarry)
                {
                    Registers.Status = oldStatus | Status.Carry;
                }

                oldStatus = Registers.Status;
                if (setZero)
                {
                    Registers.Status = oldStatus | Status.Zero;
                }

                // TODO: Is this correct?
                Registers.UpdateZeroNegative(Registers.YIndex);

                address.Free();
            }
        }
    }
}
