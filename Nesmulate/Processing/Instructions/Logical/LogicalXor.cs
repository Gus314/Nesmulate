using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Logical
{
    public class LogicalXor : Instruction
    {
        private AddressResolver addressResolver;

        public LogicalXor(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new LogicalXor(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct LogicalXor.");
                registers.ProgramCounter += 2;
                return new Optional<Instruction>();
            }
        }
        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;
                Registers.Accumulator = (byte)(Registers.Accumulator ^ *c);
                Registers.UpdateZeroNegative(Registers.Accumulator);
            }
        }
    }
}
