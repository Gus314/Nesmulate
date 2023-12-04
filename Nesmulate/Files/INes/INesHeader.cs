using Nesmulate.Utilities;

namespace Nesmulate.Files.INes
{
    public class INesHeader
    {
        public byte PrgRomSize { get; set; }
        public byte ChrRomSize { get; set; }
        public byte Flags6 { get; set; }
        public byte Flags7 { get; set; }
        public byte Flags8 { get; set; }
        public byte Flags9 { get; set; }
        public byte Flags10 { get; set; }

        private INesHeader(byte[] data)
        {
            // TODO: Verify. 
            // TODO: Implement flags.
            PrgRomSize = data[4];
            ChrRomSize = data[5];
        }

        public static Optional<INesHeader> Build(byte[] data)
        {
            var valid = true;
            valid &= data.Length == 16;
            valid &= data[0] == 0x4E;
            valid &= data[1] == 0x45;
            valid &= data[2] == 0x53;
            valid &= data[3] == 0x1A;

            if(valid)
            {
                return new Optional<INesHeader>(new INesHeader(data));
            }
            else
            {
                // Invalid header.
                return new Optional<INesHeader>();
            }
        }
    }
}
