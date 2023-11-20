using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Instructions
{
    public abstract class Instruction
    {
        protected Instruction(Registers registers)
        {
            Registers = registers;
        }

        protected Registers Registers{get; set;}

        public abstract void Execute();
    }
}
