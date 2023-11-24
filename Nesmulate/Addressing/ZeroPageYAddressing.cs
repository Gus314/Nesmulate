using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class ZeroPageYAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public ZeroPageYAddressing(byte address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override GCHandle ResolveAddress()
        {
            byte indexedAddress = (byte)(address + registers.YIndex); // TODO: Check that this wraps.
            return GCHandle.Alloc(memory.Entries[indexedAddress], GCHandleType.Pinned);
        }
    }
}
