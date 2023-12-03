using System.Runtime.InteropServices;

namespace Nesmulate.Processing.Addressing
{
    public class AbsoluteYAddressing : AddressResolver
    {
        private ushort address;
        private Memory memory;
        private Registers registers;

        public AbsoluteYAddressing(ushort address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {

                    return (nint)(entriesP + address + registers.YIndex);
                }
            }
        }
    }
}
