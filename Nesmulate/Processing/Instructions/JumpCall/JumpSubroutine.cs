using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.JumpCall
{
    public class JumpSubroutine : Instruction
    {
        private AddressResolver addressResolver;
        private Memory memory;

        public JumpSubroutine(Registers registers, AddressResolver addressResolver, Memory memory) : base(registers)
        {
            this.addressResolver = addressResolver;
            this.memory = memory;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new JumpSubroutine(registers, ar.Value, memory));
            }
            else
            {
                NesLogger.Log("Unable to construct JumpSubroutine.");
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
                var returnAddress = Registers.ProgramCounter - 1; // TODO: What about underflow?

                // Push address-1 of return point onto stack.
                memory.Entries[Registers.StackPointer] = (byte)returnAddress;
                Registers.StackPointer += 1;

                Registers.ProgramCounter = *c; // TODO: Need a way of retrieving C502 memory address?

            }
        }
    }
}
