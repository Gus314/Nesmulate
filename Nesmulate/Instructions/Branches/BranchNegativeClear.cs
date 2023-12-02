using Nesmulate.Addressing;
using Nesmulate.Enums;

namespace Nesmulate.Instructions.IncDec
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
                byte* c = (byte*)address.AddrOfPinnedObject();
                var branch = !Registers.Status.HasFlag(Status.Negative);

                if (branch)
                {
                    Registers.ProgramCounter += *c;
                }

                address.Free();
            }
        }
    }
}
