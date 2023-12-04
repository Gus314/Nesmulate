using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Logical
{
    public class LogicalBit : Instruction
    {
        private AddressResolver addressResolver;

        public LogicalBit(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;
                byte a = 0xFF;
                byte result = (byte)(*c & a);
                Registers.UpdateZeroNegative(result);
            }
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new LogicalBit(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct LogicalBit.");
                registers.ProgramCounter += 2;
                return new Optional<Instruction>();
            }
        }
    }
}
