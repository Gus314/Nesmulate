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

        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {
                    var indirectedAddress = *(entriesP + address);                    
                    return (nint)(entriesP + indirectedAddress);
                }
            }
        }
    }
}
