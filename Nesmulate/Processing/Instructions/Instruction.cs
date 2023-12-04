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

        public int NumberOfCycles { get { return 2; } } // TODO: Fix this.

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
