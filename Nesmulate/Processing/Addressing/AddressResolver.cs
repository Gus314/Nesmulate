namespace Nesmulate.Processing.Addressing
{
    public abstract class AddressResolver
    {
        public abstract nint ResolveAddress();
        public abstract ushort BytesUsed(); // For incrementing the PC, therefore ushort.
    }
}
