using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class ImplicitAddressing : AddressResolver
    {
        public override nint ResolveAddress()
        {
            // Nothing to do.
            return 0;
        }
    }
}
