using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Processing.Instructions.Shifts
{
    public class ArithmeticShiftLeft : Instruction
    {
        private AddressResolver addressResolver;

        public ArithmeticShiftLeft(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;
                var carry = *c >= 127; // bit 7 set.
                *c = (byte)(*c << 1);
                Registers.UpdateZeroNegative(*c);

                var carryFlag = Status.Carry;
                var oldStatus = Registers.Status;
                var newStatus = oldStatus | carryFlag;
                Registers.Status = newStatus;
            }
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new ArithmeticShiftLeft(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct ArithmeticShiftLeft.");
                registers.ProgramCounter += 2;
                return new Optional<Instruction>();
            }
        }
    }
}
