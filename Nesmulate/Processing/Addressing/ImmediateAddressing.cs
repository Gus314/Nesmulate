using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Nesmulate.Processing.Addressing
{
    public class ImmediateAddressing : AddressResolver
    {
        private byte value;

        public ImmediateAddressing(byte value)
        {
            this.value = value;
        }

        public override ushort BytesUsed()
        {
            return 0;
        }


        public override nint ResolveAddress()
        {
            unsafe
            {
                fixed (byte* x = &value)
                {
                    return (nint)x;
                }
            }
        }
    }
}
