using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class IndexedIndirectAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public IndexedIndirectAddressing(byte address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override GCHandle ResolveAddress()
        {
            var actualAddress = (byte)(address + registers.XIndex); // TODO: Check for wrapping.
            return GCHandle.Alloc(memory.Entries[actualAddress], GCHandleType.Pinned);
        }
    }
}
