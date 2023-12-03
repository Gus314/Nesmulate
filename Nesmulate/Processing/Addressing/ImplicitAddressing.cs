using System.Runtime.InteropServices;

namespace Nesmulate.Processing.Addressing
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
