using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Processing.Instructions.Shifts
{
    public class LogicalShiftRight : Instruction
    {
        private AddressResolver addressResolver;

        public LogicalShiftRight(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new LogicalShiftRight(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct LogicalShiftRight.");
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
                var carry = *c % 2 == 1; // bit 0 set.
                *c = (byte)(*c >> 1);
                Registers.UpdateZeroNegative(*c);

                var carryFlag = Status.Carry;
                var oldStatus = Registers.Status;
                var newStatus = oldStatus | carryFlag;
                Registers.Status = newStatus;


            }

        }
    }
}
