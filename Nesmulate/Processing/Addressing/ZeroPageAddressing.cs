using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace Nesmulate.Processing.Addressing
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

        public override ushort BytesUsed()
        {
            return 2;
        }

        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {

                    return (nint)(entriesP + address);
                }
            }
        }
    }
}
