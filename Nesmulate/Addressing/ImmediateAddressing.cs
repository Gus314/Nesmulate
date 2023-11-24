using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class ImmediateAddressing : AddressResolver
    {
        private int address;
        private Memory memory;

        public ImmediateAddressing(int address, Memory memory)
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
