using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Shifts
{
    public class RotateRight : Instruction
    {
        private AddressResolver addressResolver;

        public RotateRight(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new RotateRight(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct RotateRight.");
                registers.ProgramCounter += 2;
                return new Optional<Instruction>();
            }
        }
        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                var hadCarry = Registers.Status.HasFlag(Status.Carry);

                byte* c = (byte*)address;
                var carry = *c % 2 == 1; // bit 0 set.
                *c = (byte)(*c >> 1);

                if (hadCarry)
                {
                    *c |= 127; // Set bit 7.
                }

                Registers.UpdateZeroNegative(*c);


            }

        }
    }
}
