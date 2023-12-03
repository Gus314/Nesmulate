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

        public override nint ResolveAddress()
        {
            return 0;
        }
    }
}
