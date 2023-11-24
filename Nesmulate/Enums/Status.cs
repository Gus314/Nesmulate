using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nesmulate.Enums
{
    [Flags]
    public enum Status
    {
        Negative = 128,
        Overflow = 64,
        Unused = 32, // Always 1,
        Break = 16,
        DecimalMode = 8,
        InterruptDisable = 4,
        Zero = 2,
        Carry = 1
    }
}
