using System.Runtime.InteropServices;

namespace Nesmulate.Addressing
{
    public abstract class AddressResolver
    {
        public abstract GCHandle ResolveAddress();
    }
}
