using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Instructions.IncDec
{
    public class IncC : Instruction
    {
        public IncC(Registers registers) : base(registers)
        {
        }

        public override void Execute()
        {
            throw new NotImplementedException();
        }
    }
}
