using Nesmulate.Processing.Addressing;
using Nesmulate.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Processing.Instructions.LoadStore
{
    public class StoreAccumulator : Instruction
    {
        private AddressResolver addressResolver;

        public StoreAccumulator(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new StoreAccumulator(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct StoreAccumulator.");
                registers.ProgramCounter += 2;
                return new Optional<Instruction>();
            }
        }
        public override void Execute()
        {
            var addressHandle = addressResolver.ResolveAddress();
            unsafe
            {
                byte* storageLocation = (byte*)addressHandle;
                *storageLocation = Registers.Accumulator;
            }
        }
    }
}
