using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Addressing
{
    public class IndirectAddressing : AddressResolver
    {
        private ushort address;
        private Memory memory;

        public IndirectAddressing(UInt16 address, Memory memory)
        {
            this.address = address;
            this.memory = memory;
        }

        public override nint ResolveAddress()
        {
            return 0;
        }
    }
}
