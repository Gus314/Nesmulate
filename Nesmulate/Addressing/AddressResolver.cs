namespace Nesmulate.Addressing
{
    public abstract class AddressResolver
    {
        public abstract unsafe byte* ResolveAddress();
    }
}
