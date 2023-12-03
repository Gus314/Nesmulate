using Nesmulate.Enums;

namespace Nesmulate
{
    public class Registers
    {
        public UInt16 ProgramCounter { get; set; }
        // PCL
        // PCH
        public byte StackPointer { get; set; }
        // TODO: Validity of StackPointer?

        public Status Status { get; set; }
        public byte[] accumulator = new byte[1]; // Required for low-level work.
        public byte Accumulator { get { return accumulator[0]; } set { accumulator[0] = value; } }
        public byte XIndex { get; set; }
        public byte YIndex { get; set; }

        public void UpdateZeroNegative(byte lastResult)
        {
            // Set 0 and negative flags.
            Status |= (lastResult == 0) ? Status.Zero : ~Status.Zero;
            Status |= (lastResult > 127) ? Status.Negative : ~Status.Negative;  // 7th bit == 1.
        }

        public override string ToString()
        {
            var result = string.Empty;

            var l0 = "<Registers>\n";
            var l1 = "ProgramCounter = " + ProgramCounter + "\n"; 
            var l2 = "StackCounter = " + StackPointer + "\n";
            var l3 = "Status = " + Status + "\n";
            var l4 = "Accumulator = " + Accumulator + "\n";
            var l5 = "XIndex = " + XIndex + "\n";
            var l6 = "YIndex = " + YIndex + "\n";
            var l7 = "</Registers>\n";

            result += l0 += l1 += l2 += l3 += l4 += l5 += l6 += l7;
            return result;
        }
    }
}
