namespace Nesmulate.Addressing
{
    public class ZeroPageYAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public ZeroPageYAddressing(byte address, Memory memory, Registers registers)
        {
            this.address = address;
            this.memory = memory;
            this.registers = registers;
        }

        public override nint ResolveAddress()
        {
            byte indexedAddress = (byte)(address + registers.YIndex); // TODO: Check that this wraps.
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
