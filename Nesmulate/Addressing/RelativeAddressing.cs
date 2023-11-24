using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Addressing
{
    public class RelativeAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public RelativeAddressing(byte address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override GCHandle ResolveAddress()
        {
            var indexedAddress = address + registers.ProgramCounter;
            return GCHandle.Alloc(memory.Entries[indexedAddress], GCHandleType.Pinned);
        }
    }
}
