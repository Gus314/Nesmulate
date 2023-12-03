using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;

namespace Nesmulate.Processing.Instructions.Branches
{
    public class BranchNegativeClear : Instruction
    {
        private AddressResolver addressResolver;

        public BranchNegativeClear(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;
                var branch = !Registers.Status.HasFlag(Status.Negative);

                if (branch)
                {
                    Registers.ProgramCounter += *c;
                }


            }
        }
    }
}
