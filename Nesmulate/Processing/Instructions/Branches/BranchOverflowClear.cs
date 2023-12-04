using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions.Branches
{
    public class BranchOverflowClear : Instruction
    {
        private AddressResolver addressResolver;

        public BranchOverflowClear(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public static Optional<Instruction> BuildFromBytes(Registers registers)
        {
            registers.ProgramCounter += 1;
            return new Optional<Instruction>(new BranchOverflowClear(registers));
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;
                var branch = !Registers.Status.HasFlag(Status.Overflow);

                if (branch)
                {
                    Registers.ProgramCounter += *c;
                }


            }
        }
    }
}
