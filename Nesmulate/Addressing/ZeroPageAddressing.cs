using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class ZeroPageAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;

        public ZeroPageAddressing(byte address, Memory memory)
        {
            this.address = address;
            this.memory = memory;
        }

        public override GCHandle ResolveAddress()
        {
            return GCHandle.Alloc(memory.Entries[address], GCHandleType.Pinned);
        }
    }
}
