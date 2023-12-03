namespace Nesmulate.Processing.Addressing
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
                    return (nint)(entriesP + indexedAddress);
                }
            }
        }
    }
}
