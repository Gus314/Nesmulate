using Nesmulate.Addressing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Instructions.IncDec
{
    public class DecC: Instruction
    {
        private Registers registers;
        private AddressResolver addressResolver;

        public DecC(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                (*c)--;
                registers.UpdateZeroNegative(*c);
            }
        }

    }
}
