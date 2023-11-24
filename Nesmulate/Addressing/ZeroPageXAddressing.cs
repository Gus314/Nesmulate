using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class ZeroPageXAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public ZeroPageXAddressing(byte address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override GCHandle ResolveAddress()
        {
            byte indexedAddress = (byte) (address + registers.XIndex); // TODO: Check that this wraps.
            return GCHandle.Alloc(memory.Entries[indexedAddress], GCHandleType.Pinned);
        }
    }
}
