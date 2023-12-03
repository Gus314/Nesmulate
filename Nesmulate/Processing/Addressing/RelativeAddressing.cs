namespace Nesmulate.Processing.Addressing
{
    public class RelativeAddressing : AddressResolver
    {
        private byte address;
        private Memory memory;
        private Registers registers;

        public RelativeAddressing(byte address, Memory memory, Registers registers)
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
            unsafe
            {
                fixed (byte* entriesP = memory.Entries)
                {

                    return (nint)(entriesP + address + registers.ProgramCounter);
                }
            }
        }
    }
}
