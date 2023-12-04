using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Arithmetic
{
    public class CompareAccumulator : Instruction
    {
        private AddressResolver addressResolver;

        public CompareAccumulator(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new CompareAccumulator(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct CompareAccumulator.");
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

                var equal = Registers.Accumulator == *c;
                var greaterThan = Registers.Accumulator > *c;

                var setCarry = greaterThan;
                var setZero = equal;
                var oldStatus = Registers.Status;
                if (setCarry)
                {
                    Registers.Status = oldStatus | Status.Carry;
                }

                oldStatus = Registers.Status;
                if (setZero)
                {
                    Registers.Status = oldStatus | Status.Zero;
                }

                // TODO: Is this correct?
                Registers.UpdateZeroNegative(Registers.Accumulator);


            }
        }
    }
}
