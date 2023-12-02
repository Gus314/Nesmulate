using Nesmulate.Addressing;
using Nesmulate.Enums;

namespace Nesmulate.Instructions.IncDec
{
    public class BranchOverflowClear : Instruction
    {
        private AddressResolver addressResolver;

        public BranchOverflowClear(Registers registers, AddressResolver addressResolver) : base(registers)
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                var branch = !Registers.Status.HasFlag(Status.Overflow);

                if (branch)
                {
                    Registers.ProgramCounter += *c;
                }

                address.Free();
            }
        }
    }
}
