using Nesmulate.Processing.Addressing;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions
{
    public abstract class Instruction
    {
        protected Instruction(Registers registers)
        {
            Registers = registers;
        }

        protected Registers Registers { get; set; }

        public abstract void Execute();

        public int NumberOfCycles { get { return 2; } } // TODO: Fix this.

        protected static Optional<AddressResolver> ReadAddressResolver(byte b1, byte b2, byte b3)
        {
            return new Optional<AddressResolver>();
        }
    }
}
