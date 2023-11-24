using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Addressing
{
    public class IndirectAddressing : AddressResolver
    {
        private ushort address;
        private Memory memory;

        public IndirectAddressing(UInt16 address, Memory memory)
        {
            this.address = address;
            this.memory = memory;
        }

        public override GCHandle ResolveAddress()
        {
            var indirectAddress1 = memory.Entries[address];
            var indirectAddress2 = memory.Entries[address+1];
            ushort leftAddress = (ushort) (indirectAddress2 | 0x0000);
            ushort rightAddress = (ushort)(indirectAddress1 | 0x0000);
            rightAddress = (ushort)(rightAddress >> 8);

            var finalAddress = leftAddress | rightAddress; // TODO: Check ordering.
            return GCHandle.Alloc(memory.Entries[finalAddress], GCHandleType.Pinned);
        }
    }
}
