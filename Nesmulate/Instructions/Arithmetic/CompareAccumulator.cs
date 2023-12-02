using Nesmulate.Addressing;
using Nesmulate.Enums;
using Nesmulate.Instructions.StatusChanges;

namespace Nesmulate.Instructions.IncDec
{
    public class CompareAccumulator : Instruction
    {
        private AddressResolver addressResolver;

        public CompareAccumulator(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();

                var equal = Registers.Accumulator == (*c);
                var greaterThan = Registers.Accumulator > (*c);

                var setCarry = greaterThan;
                var setZero = equal;
                var oldStatus = Registers.Status;
                if(setCarry)
                {
                    Registers.Status = oldStatus | Status.Carry;
                }
                
                oldStatus = Registers.Status;
                if (setZero)
                {
                    Registers.Status = oldStatus | Status.Zero;
                }

                // TODO: Is this correct?
                Registers.UpdateZeroNegative(Registers.Accumulator);

                address.Free();
            }
        }
    }
}
