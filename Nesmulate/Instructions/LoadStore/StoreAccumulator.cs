using Nesmulate.Addressing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Instructions.LoadStore
{
    public class StoreAccumulator: Instruction
    {
        private Registers registers;
        private AddressResolver addressResolver;

        public StoreAccumulator(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            unsafe
            {
                byte* storageLocation = (byte*) addressHandle.AddrOfPinnedObject();
                *storageLocation = registers.Accumulator;
                registers.UpdateZeroNegative(registers.Accumulator);
            }
        }
    }
}
