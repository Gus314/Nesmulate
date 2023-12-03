using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;

namespace Nesmulate.Processing.Instructions.Branches
{
    public class BranchCarrySet : Instruction
    {
        private AddressResolver addressResolver;

        public BranchCarrySet(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address;
                var branch = Registers.Status.HasFlag(Status.Carry);

                if (branch)
                {
                    Registers.ProgramCounter += *c;
                }


            }
        }
    }
}
