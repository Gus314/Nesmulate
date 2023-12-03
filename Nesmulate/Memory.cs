using System.Runtime.InteropServices;

namespace Nesmulate
{
    public class Memory
    {
        // TODO: Set memory size.
        public byte[] Entries = new byte[0xFFFF];
        private const int memorySize = 0xFFFF; // TODO: Check this.
        private GCHandle handle; // Keeps the entries pinned in memory.

        public Memory()
        {

            // Initialise memory.
            for(var i = 0; i < memorySize; i++)
            {
                Entries[i] = 0;
            }

            handle = GCHandle.Alloc(Entries, GCHandleType.Pinned);
        }
    }
}
