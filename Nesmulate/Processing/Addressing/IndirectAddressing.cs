namespace Nesmulate.Processing.Addressing
{
    public class IndirectAddressing : AddressResolver
    {
        private ushort address;
        private Memory memory;

        public IndirectAddressing(ushort address, Memory memory)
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
                    var indirectedAddress = *(entriesP + address);
                    return (nint)(entriesP + indirectedAddress);
                }
            }
        }
    }
}
