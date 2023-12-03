using Nesmulate.Enums;
using Nesmulate.Instructions.StatusChanges;
using Nesmulate.Processing.Addressing;

namespace Nesmulate.Processing.Instructions.Arithmetic
{
    public class CompareXRegister : Instruction
    {
        private AddressResolver addressResolver;

        public CompareXRegister(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;

                var equal = Registers.XIndex == *c;
                var greaterThan = Registers.XIndex > *c;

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
                Registers.UpdateZeroNegative(Registers.XIndex);


            }
        }
    }
}
