namespace Nesmulate.Processing.Addressing
{
    public class AbsoluteAddressing : AddressResolver
    {
        private ushort address;
        private Memory memory;

        public AbsoluteAddressing(ushort address, Memory memory)
        {
            this.address = address;
            this.memory = memory;
            this.address = address;
        }

        public override ushort BytesUsed()
        {
            return 3;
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
