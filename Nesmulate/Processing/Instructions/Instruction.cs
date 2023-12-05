using Nesmulate.Processing.Addressing;
using Nesmulate.Utilities;

namespace Nesmulate.Processing.Instructions
{
    public abstract class Instruction
    {
        protected Instruction(Registers registers)
        {
            Registers = registers;
        }

        protected Registers Registers { get; set; }

        public abstract void Execute();

        public int NumberOfCycles { get; set; }

        public void UpdateCycleCount(byte opcode, bool pageCrossed)
        {
            var pageCross = pageCrossed ? 1 : 0;

            NumberOfCycles = 0;
            // TBD: Support modified cycle counts based on various conditions (including but not limited to a page being crossed).
            switch(opcode)
            {
                case 0x72: NumberOfCycles = 5; return;
                case 0x32: NumberOfCycles = 5; return;
                case 0xD2: NumberOfCycles = 5; return;
                case 0x52: NumberOfCycles = 5; return;
                case 0xB2: NumberOfCycles = 5; return;
                case 0x12: NumberOfCycles = 5; return;
                case 0xF2: NumberOfCycles = 5; return;
                case 0x92: NumberOfCycles = 5; return;
                case 0x89: NumberOfCycles = 2; return;
                case 0x34: NumberOfCycles = 4; return;
                case 0x3C: NumberOfCycles = 4; return;
                case 0x3A: NumberOfCycles = 2; return;
                case 0x1A: NumberOfCycles = 2; return;
                case 0x7C: NumberOfCycles = 6; return;
                case 0x80: NumberOfCycles = 3; return;
                case 0xDA: NumberOfCycles = 3; return;
                case 0x5A: NumberOfCycles = 3; return;
                case 0xFA: NumberOfCycles = 4; return;
                case 0x7A: NumberOfCycles = 4; return;
                case 0x64: NumberOfCycles = 3; return;
                case 0x74: NumberOfCycles = 4; return;
                case 0x9C: NumberOfCycles = 4; return;
                case 0x9E: NumberOfCycles = 5; return;
                case 0x14: NumberOfCycles = 5; return;
                case 0x1C: NumberOfCycles = 6; return;
                case 0x04: NumberOfCycles = 5; return;
                case 0x0C: NumberOfCycles = 6; return;
                case 0x0F: NumberOfCycles = 5; return;
                case 0x1F: NumberOfCycles = 5; return;
                case 0x2F: NumberOfCycles = 5; return;
                case 0x3F: NumberOfCycles = 5; return;
                case 0x4F: NumberOfCycles = 5; return;
                case 0x5F: NumberOfCycles = 5; return;
                case 0x6F: NumberOfCycles = 5; return;
                case 0x7F: NumberOfCycles = 5; return;
                case 0x8F: NumberOfCycles = 5; return;
                case 0x9F: NumberOfCycles = 5; return;
                case 0xAF: NumberOfCycles = 5; return;
                case 0xBF: NumberOfCycles = 5; return;
                case 0xCF: NumberOfCycles = 5; return;
                case 0xDF: NumberOfCycles = 5; return;
                case 0xEF: NumberOfCycles = 5; return;
                case 0xFF: NumberOfCycles = 5; return;
                case 0x07: NumberOfCycles = 5; return;
                case 0x17: NumberOfCycles = 5; return;
                case 0x27: NumberOfCycles = 5; return;
                case 0x37: NumberOfCycles = 5; return;
                case 0x47: NumberOfCycles = 5; return;
                case 0x57: NumberOfCycles = 5; return;
                case 0x67: NumberOfCycles = 5; return;
                case 0x77: NumberOfCycles = 5; return;
                case 0x87: NumberOfCycles = 5; return;
                case 0x97: NumberOfCycles = 5; return;
                case 0xA7: NumberOfCycles = 5; return;
                case 0xB7: NumberOfCycles = 5; return;
                case 0xC7: NumberOfCycles = 5; return;
                case 0xD7: NumberOfCycles = 5; return;
                case 0xE7: NumberOfCycles = 5; return;
                case 0xF7: NumberOfCycles = 5; return;
                case 0xDB: NumberOfCycles = 3; return;
                case 0xCB: NumberOfCycles = 3; return;
                case 0x00: NumberOfCycles = 7; return;
                case 0x1E: NumberOfCycles = 6; return;
                case 0x5E: NumberOfCycles = 6; return;
                case 0x3E: NumberOfCycles = 6; return;
                case 0x7E: NumberOfCycles = 6; return;
                case 0x69: NumberOfCycles = 2; return;
                case 0x65: NumberOfCycles = 3; return;
                case 0x75: NumberOfCycles = 4; return;
                case 0x71: NumberOfCycles = 5; return;
                case 0x61: NumberOfCycles = 6; return;
                case 0x6D: NumberOfCycles = 4; return;
                case 0x7D: NumberOfCycles = 4; return;
                case 0x79: NumberOfCycles = 4; return;
                case 0xE9: NumberOfCycles = 2; return;
                case 0xE5: NumberOfCycles = 3; return;
                case 0xF5: NumberOfCycles = 4; return;
                case 0xF1: NumberOfCycles = 5; return;
                case 0xE1: NumberOfCycles = 6; return;
                case 0xED: NumberOfCycles = 4; return;
                case 0xFD: NumberOfCycles = 4; return;
                case 0xF9: NumberOfCycles = 4; return;
                case 0x6C: NumberOfCycles = 6; return;
                default: NesLogger.Log("Instruction::UpdateCycleCount - Unexpected opcode"); return;
            }
        }

        protected static Optional<AddressResolver> ReadAddressResolver(Registers registers, Memory memory, byte opcode, byte b1, byte b2)
        {
            ushort twoAddressBytes = (ushort)((b2 << 8) | b1); // Little endian.
            AddressResolver resolver = null;

            switch (opcode)
            {
                case 0x0D:
                case 0x0E:
                case 0x20:
                case 0x2C:
                case 0x2D:
                case 0x2E:
                case 0x4C:
                case 0x4D:
                case 0x4E:
                case 0x6D:
                case 0x6E:
                case 0x8C:
                case 0x8D:
                case 0x8E:
                case 0xAC:
                case 0xAD:
                case 0xAE:
                case 0xCC:
                case 0xCD:
                case 0xCE:
                case 0xEC:
                case 0xED:
                case 0xEE:
                    {
                        resolver = new AbsoluteAddressing(twoAddressBytes, memory);
                        break;
                    }
                case 0x1D:
                case 0x1E:
                case 0x3D:
                case 0x3E:
                case 0x5D:
                case 0x5E:
                case 0x7D:
                case 0x7E:
                case 0x9D:
                case 0xBC:
                case 0xBD:
                case 0xDD:
                case 0xDE:
                case 0xFD:
                case 0xFE:
                    {
                        resolver = new AbsoluteXAddressing(twoAddressBytes, memory, registers);
                        break;
                    }
                case 0x19:
                case 0x39:
                case 0x59:
                case 0x79:
                case 0x99:
                case 0xB9:
                case 0xBE:
                case 0xD9:
                case 0xF9:
                    {
                        resolver = new AbsoluteYAddressing(twoAddressBytes, memory, registers);
                        break;
                    }
                case 0x0A:
                case 0x2A:
                case 0x4A:
                case 0x6A:
                    {
                        resolver = new AccumulatorAddressing(registers);
                        break;
                    }
                case 0x09:
                case 0x29:
                case 0x49:
                case 0x69:
                case 0xA0:
                case 0xA2:
                case 0xA9:
                case 0xC0:
                case 0xC9:
                case 0xE0:
                case 0xE9:
                    {
                        resolver = new ImmediateAddressing(b1);
                        break;
                    }
                case 0x00:
                case 0x40:
                case 0x60:
                case 0xEA:
                    {
                        resolver = new ImplicitAddressing(); // TODO: Check implied = implicit.
                        break;
                    }
                case 0x01:
                case 0x21:
                case 0x41:
                case 0x61:
                case 0x81:
                case 0xA1:
                case 0xC1:
                case 0xE1:
                    {
                        resolver = new IndexedIndirectAddressing(b1, memory, registers);
                        break;
                    }
                case 0x6C:
                    {
                        resolver = new IndirectAddressing(twoAddressBytes, memory);
                        break;
                    }
                case 0x11:
                case 0x31:
                case 0x51:
                case 0x71:
                case 0x91:
                case 0xB1:
                case 0xD1:
                case 0xF1:
                    {
                        resolver = new IndirectIndexedAddressing(b1, memory, registers);
                        break;
                    }
                case 0xFF:
                case 0x10:
                case 0xD0:
                case 0x30:
                case 0x50:
                case 0x70:
                case 0xF0:
                    {
                        resolver = new RelativeAddressing(b1, memory, registers);
                        break;
                    }
                case 0x05:
                case 0x06:
                case 0x24:
                case 0x25:
                case 0x26:
                case 0x45:
                case 0x46:
                case 0x65:
                case 0x66:
                case 0x84:
                case 0x85:
                case 0x86:
                case 0xA4:
                case 0xA5:
                case 0xA6:
                case 0xC4:
                case 0xC5:
                case 0xC6:
                case 0xE4:
                case 0xE5:
                case 0xE6:
                    {
                        resolver = new ZeroPageAddressing(b1, memory);
                        break;
                    }
                case 0x15:
                case 0x16:
                case 0x35:
                case 0x36:
                case 0x55:
                case 0x56:
                case 0x75:
                case 0x76:
                case 0x94:
                case 0x95:
                case 0xB4:
                case 0xB5:
                case 0xD5:
                case 0xD6:
                case 0xF5:
                case 0xF6:
                    {
                        resolver = new ZeroPageXAddressing(b1, memory, registers);
                        break;
                    }
                case 0x96:
                case 0xB6:
                    {
                        resolver = new ZeroPageYAddressing(b1, memory, registers);
                        break;
                    }
                default:
                    return new Optional<AddressResolver>();
            }

            return (resolver is null) ? new Optional<AddressResolver>() : new Optional<AddressResolver>(resolver);
        }
    }
}
