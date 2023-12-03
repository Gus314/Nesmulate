using System.Runtime.InteropServices;

namespace Nesmulate.Processing.Addressing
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

        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {
                    var indirectedAddress = *(entriesP + address + registers.XIndex);
                    return (nint)(entriesP + indirectedAddress);
                }
            }
        }
    }
}
