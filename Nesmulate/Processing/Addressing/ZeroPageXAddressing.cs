namespace Nesmulate.Processing.Addressing
{
    public class ZeroPageXAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public ZeroPageXAddressing(byte address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override ushort BytesUsed()
        {
            return 2;
        }

        public override nint ResolveAddress()
        {
            byte indexedAddress = (byte)(address + registers.XIndex); // TODO: Check that this wraps.
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {
                    return (nint)(entriesP + indexedAddress);
                }
            }
        }
    }
}
