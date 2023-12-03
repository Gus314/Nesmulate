namespace Nesmulate.Addressing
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

        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {
                    // Prevent the address from changing before it is resolved. TODO: There is still time for this to fail.
                    return (nint) (entriesP + address);
                }
            }
        }
    }
}
