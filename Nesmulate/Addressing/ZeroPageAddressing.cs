using Microsoft.Win32;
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

        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {
                    // Prevent the address from changing before it is resolved. TODO: There is still time for this to fail.
                    return (nint)(entriesP + address);
                }
            }
        }
    }
}
