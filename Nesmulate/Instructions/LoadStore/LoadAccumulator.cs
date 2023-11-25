using Nesmulate.Addressing;
using Nesmulate.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
