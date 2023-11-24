using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public class ImplicitAddressing : AddressResolver
    {
        public override GCHandle ResolveAddress()
        {
            // Nothing to do.
            return GCHandle.Alloc(null);
        }
    }
}
