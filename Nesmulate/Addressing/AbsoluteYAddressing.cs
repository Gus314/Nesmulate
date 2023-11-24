using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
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

        public override GCHandle ResolveAddress()
        {
            var indexedAddress = address + registers.YIndex;
            return GCHandle.Alloc(memory.Entries[indexedAddress], GCHandleType.Pinned);
        }
    }
}
