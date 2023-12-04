using Nesmulate.Files.INes;
using Nesmulate.Utilities;

namespace Nesmulate.Files.iNES
{
    public class INesFile
    {
        private const int maxFilesize = 48000;
        public byte[] Data = new byte[maxFilesize]; // TODO: Can this be made into a property rather than a public field?
        public INesHeader header; 

        // Header (16 bytes)
        // Trainer, if present (0 or 512 bytes)
        // PRG Rom data (16384*x bytes)
        // CHR ROM data, if present (8192*y bytes)
        // PlayChoice INST-ROM, if present (0 or 8192 bytes)
        // PlayChoice PROM, if present (16 bytes Data, 16 bytes CounterOut)
        // Title, if present (127 or 128 bytes).
        private INesFile()
        {
            // TODO: Load.;
        }

        // Flags6 bit 3 is Trainer flag
        private bool TrainerBitSet(byte b)
        {
            byte mask = 8;
            return (b & mask) != 0;
        }
        private bool HasTrainer => TrainerBitSet(header.Flags6);
        public int PrgRomStart => (HasTrainer) ? 528 : 16;
        public int PrgRomEnd => PrgRomStart + (header.PrgRomSize * 16384);

        private static byte[] GetFileBytes()
        {
            // TODO: Check for errors.
            return File.ReadAllBytes(@"C:\\Users\\rince\\Downloads\\mariobros.nes"); // TODO: Path should not be hard-coded..
        }

        public static Optional<INesFile> Load()
        {
            var data = GetFileBytes();
            const int headerSize = 16;
            var headerBytes = new byte[headerSize];
            for (var i = 0; i < headerSize; i++)
            {
                headerBytes[i] = data[i];
            }

            var header = INesHeader.Build(headerBytes);

            if(header.HasValue)
            {
                var result = new INesFile();
                result.Data = data;
                result.header = header.Value;
                return new Optional<INesFile>(result);
            }

            // Invalid header.
            NesLogger.Log("INesFile::Load - Invalid header.");

            return new Optional<INesFile>();
        }
    }
}
