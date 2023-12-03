using System.Runtime.InteropServices;

namespace Nesmulate.Processing.Addressing
{
    public class ImplicitAddressing : AddressResolver
    {
        public override ushort BytesUsed()
        {
            return 0;
        }

        public override nint ResolveAddress()
        {
            // Nothing to do.
            return 0;
        }
    }
}
