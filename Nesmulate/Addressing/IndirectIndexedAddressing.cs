using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Addressing
{
    public class IndirectIndexedAddressing: AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public IndirectIndexedAddressing(byte address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override nint ResolveAddress()
        {
            byte indirected = memory.Entries[address];

            byte indexedAddress = (byte)(indirected + registers.YIndex); // TODO: Check that this wraps.
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {
                    // Prevent the address from changing before it is resolved. TODO: There is still time for this to fail.
                    return (nint)(entriesP + indexedAddress);
                }
            }
        }
    }
}
