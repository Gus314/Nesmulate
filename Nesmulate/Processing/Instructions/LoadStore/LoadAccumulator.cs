using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.Arithmetic;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.LoadStore
{
    public class LoadAccumulator : Instruction
    {
        private AddressResolver addressResolver;

        public LoadAccumulator(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            unsafe
            {
                var addressHandle = (byte*)addressResolver.ResolveAddress();
                byte loadedByte = *addressHandle;
                Registers.Accumulator = loadedByte;
                Registers.UpdateZeroNegative(loadedByte);
            }
        }


        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new LoadAccumulator(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct LoadAccumulator.");
                registers.ProgramCounter += 2;
                return new Optional<Instruction>();
            }
        }
    }
}
