using System.Net;
using System;
using System.Runtime.InteropServices;

namespace Nesmulate.Processing.Addressing
{
    public unsafe class AccumulatorAddressing : AddressResolver
    {
        private Registers registers;

        public AccumulatorAddressing(Registers registers)
        {
            this.registers = registers;
        }

        public override ushort BytesUsed()
        {
            return 1;
        }

        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* acc = registers.accumulator)
                {
                    return (nint)acc;
                }
            }
        }
    }
}
