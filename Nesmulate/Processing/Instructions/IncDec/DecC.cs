using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Processing.Instructions.IncDec
{
    public class DecC : Instruction
    {
        private AddressResolver addressResolver;

        public DecC(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new DecC(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct DecC.");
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
                (*c)--;
                Registers.UpdateZeroNegative(*c);
            }
        }

    }
}
