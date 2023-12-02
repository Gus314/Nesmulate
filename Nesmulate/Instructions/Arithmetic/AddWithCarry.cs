using Nesmulate.Addressing;
using Nesmulate.Enums;
using Nesmulate.Instructions.StatusChanges;

namespace Nesmulate.Instructions.IncDec
{
    public class AddWithCarry : Instruction
    {
        private AddressResolver addressResolver;

        public AddWithCarry(Registers registers, AddressResolver addressResolver) : base(registers) 
        {
            this.addressResolver = addressResolver;
        }

        public override void Execute()
        {
            var address = addressResolver.ResolveAddress();
            unsafe
            {
                byte* c = (byte*)address.AddrOfPinnedObject();
                int intC = (int)(*c);
                int intA = (int)(Registers.Accumulator);
                var carry = (intC + intA > 255);

                Registers.Accumulator += *c;

                if(carry)
                {
                    var setCarry = new SetCarryFlag(Registers);
                    setCarry.Execute();
                }

                // TODO: Set overflow flag properly, this complex condition is just a wild guess.
                if(intC < 127 && intC > 64 && intA < 127 && intA > 64)
                {
                    var overflowFlag = Status.Overflow;
                    var oldStatus = Registers.Status;
                    Registers.Status = oldStatus | overflowFlag;
                }

                Registers.UpdateZeroNegative(Registers.Accumulator);

                address.Free();
            }
        }
    }
}
