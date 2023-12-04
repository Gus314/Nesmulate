using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Arithmetic
{
    public class SubtractWithCarry : Instruction
    {
        private AddressResolver addressResolver;

        public SubtractWithCarry(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new SubtractWithCarry(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct SubtractWithCarry.");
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

                Registers.Accumulator -= *c;

                // TODO: Set overflow flag properly, this condition is just a wild guess.
                if (intC > intA)
                {
                    var overflowFlag = Status.Overflow;
                    var oldStatus = Registers.Status;
                    Registers.Status = oldStatus | overflowFlag;
                }

                var carry = !Registers.Status.HasFlag(Status.Overflow);
                if (!carry) // May be cleared but not set by a subtraction. // TODO: Check this.
                {
                    var setCarry = new SetCarryFlag(Registers);
                    setCarry.Execute();
                }

                Registers.UpdateZeroNegative(Registers.Accumulator);


            }
        }
    }
}
