using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Arithmetic
{
    public class AddWithCarry : Instruction
    {
        private AddressResolver addressResolver;

        public AddWithCarry(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new AddWithCarry(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct AddWithCarry.");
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
                int intC = *c;
                int intA = Registers.Accumulator;
                var carry = intC + intA > 255;

                Registers.Accumulator += *c;

                if (carry)
                {
                    var setCarry = new SetCarryFlag(Registers);
                    setCarry.Execute();
                }

                // TODO: Set overflow flag properly, this complex condition is just a wild guess.
                if (intC < 127 && intC > 64 && intA < 127 && intA > 64)
                {
                    var overflowFlag = Status.Overflow;
                    var oldStatus = Registers.Status;
                    Registers.Status = oldStatus | overflowFlag;
                }

                Registers.UpdateZeroNegative(Registers.Accumulator);
            }
        }
    }
}
