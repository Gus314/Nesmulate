using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.JumpCall
{
    public class JumpLocation : Instruction
    {
        // TODO: Check real-world C502 bug.

        private AddressResolver addressResolver;

        public JumpLocation(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new JumpLocation(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct JumpLocation.");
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
                Registers.ProgramCounter = *c; // TODO: Need a way of retrieving C502 memory address?

            }
        }
    }
}
