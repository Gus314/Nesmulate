using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class AbsoluteAddressing : AddressResolver
    {
        private ushort address;
        private Memory memory;

        public AbsoluteAddressing(UInt16 address, Memory memory)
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
