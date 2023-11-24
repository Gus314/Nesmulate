using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public unsafe class AccumulatorAddressing : AddressResolver
    {
        private Registers registers;

        public AccumulatorAddressing(Registers registers)
        {
            this.registers = registers;
        }

        public override GCHandle ResolveAddress()
        {
            return GCHandle.Alloc(registers.Accumulator, GCHandleType.Pinned);
        }
    }
}
