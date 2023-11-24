using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class AbsoluteXAddressing : AddressResolver
    {
        private ushort address;
        private Memory memory;
        private Registers registers;

        public AbsoluteXAddressing(ushort address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override GCHandle ResolveAddress()
        {
            var indexedAddress = address + registers.XIndex;
            return GCHandle.Alloc(memory.Entries[indexedAddress], GCHandleType.Pinned);
        }
    }
}
