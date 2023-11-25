using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using Nesmulate.Enums;

namespace Nesmulate
{
    public class Registers
    {
        public UInt16 ProgramCounter { get; set; }
        // PCL
        // PCH
        public byte StackPointer { get; set; }
        public Status Status { get; set; }
        public byte Accumulator { get; set; }
        public byte XIndex { get; set; }
        public byte YIndex { get; set; }

        public void UpdateZeroNegative(byte lastResult)
        {
            // Set 0 and negative flags.
            Status |= (lastResult == 0) ? Status.Zero : ~Status.Zero;
            Status |= (lastResult > 127) ? Status.Negative : ~Status.Negative;  // 7th bit == 1.
        }
    }
}
