using Nesmulate.Addressing;
using Nesmulate.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Instructions.Shifts
{
    public class ArithmeticShiftLeft : Instruction
    {
        private AddressResolver addressResolver;

        public ArithmeticShiftLeft(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                var carry = (*c) >= 127; // bit 7 set.
                *c = (byte) (*c << 1);
                Registers.UpdateZeroNegative(*c);

                var carryFlag = Status.Carry;
                var oldStatus = Registers.Status;
                var newStatus = (oldStatus | carryFlag);
                Registers.Status = newStatus;

                address.Free();
            }

        }
    }
}
