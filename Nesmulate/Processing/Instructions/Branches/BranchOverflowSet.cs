using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Branches
{
    public class BranchOverflowSet : Instruction
    {
        private AddressResolver addressResolver;

        public BranchOverflowSet(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            registers.ProgramCounter += 1;
            var ar = ReadAddressResolver(registers, memory, opcode, b1, b2); if (ar.HasValue)
            {
                registers.ProgramCounter += ar.Value.BytesUsed();
                return new Optional<Instruction>(new BranchOverflowSet(registers, ar.Value));
            }
            else
            {
                NesLogger.Log("Unable to construct BranchOverflowSet.");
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
                var branch = Registers.Status.HasFlag(Status.Overflow);

                if (branch)
                {
                    Registers.ProgramCounter += *c;
                }


            }
        }
    }
}
