using Nesmulate.Enums;
using Nesmulate.Processing.Addressing;
using Nesmulate.Processing.Instructions;
using Nesmulate.Processing.Instructions.Arithmetic;
using Nesmulate.Processing.Instructions.Branches;
using Nesmulate.Processing.Instructions.IncDec;
using Nesmulate.Processing.Instructions.JumpCall;
using Nesmulate.Processing.Instructions.LoadStore;
using Nesmulate.Processing.Instructions.Logical;
using Nesmulate.Processing.Instructions.Register;
using Nesmulate.Processing.Instructions.Shifts;
using Nesmulate.Processing.Instructions.Stack;
using Nesmulate.Processing.Instructions.StatusChanges;
using Nesmulate.Processing.Instructions.System;
using Nesmulate.Utilities;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;

namespace Nesmulate.Processing.InstructionReading
{
    public class RealInstructionReader : IInstructionReader
    {
        private Memory memory;
        private Registers registers;

        public RealInstructionReader(Memory memory, Registers registers)
        {
            this.memory = memory;
            this.registers = registers;
        }

        Optional<Instruction> IInstructionReader.ReadInstruction()
        {
            var start = registers.ProgramCounter;
            var opcode = memory.Entries[start];
            var arg0 = memory.Entries[start + 1];
            var arg1 = memory.Entries[start + 2];

            // TODO: Cycle count per instruction..
            switch (opcode)
            {
                case 0x69:
                case 0x65:
                case 0x75:
                case 0x6D:
                case 0x7D:
                case 0x79:
                case 0x61:
                case 0x71:
                    return AddWithCarry.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xD8:
                    return ClearDecimalMode.BuildFromBytes(registers);
                case 0x78:
                    return SetInterruptDisable.BuildFromBytes(registers);
                case 0xA9:
                case 0xA5:
                case 0xB5:
                case 0xAD:
                case 0xBD:
                case 0xB9:
                case 0xA1:
                case 0xB1:
                    return LoadAccumulator.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xA2:
                case 0xA6:
                case 0xB6:
                case 0xAE:
                case 0xBE:
                    return LoadX.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x0A:
                case 0x06:
                case 0x16:
                case 0x0E:
                case 0x1E:
                    return ArithmeticShiftLeft.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x24:
                case 0x2C:
                    return LogicalBit.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xC9:
                case 0xC5:
                case 0xD5:
                case 0xCD:
                case 0xDD:
                case 0xD9:
                case 0xC1:
                case 0xD1:
                    return CompareAccumulator.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xE9:
                case 0xE5:
                case 0xF5:
                case 0xED:
                case 0xFD:
                case 0xF9:
                case 0xE1:
                case 0xF1:
                    return SubtractWithCarry.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x85:
                case 0x95:
                case 0x8D:
                case 0x9D:
                case 0x99:
                case 0x81:
                case 0x91:
                    return StoreAccumulator.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x86:
                case 0x96:
                case 0x8E:
                    return StoreX.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x84:
                case 0x94:
                case 0x8C:
                    return StoreY.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x6A:
                case 0x66:
                case 0x76:
                case 0x6E:
                case 0x7E:
                    return RotateRight.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x2A:
                case 0x26:
                case 0x36:
                case 0x2E:
                case 0x3E:
                    return RotateLeft.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x09:
                case 0x05:
                case 0x15:
                case 0x0D:
                case 0x1D:
                case 0x19:
                case 0x01:
                case 0x11:
                    return LogicalOr.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x49:
                case 0x45:
                case 0x55:
                case 0x4D:
                case 0x5D:
                case 0x59:
                case 0x41:
                case 0x51:
                    return LogicalXor.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x4A:
                case 0x46:
                case 0x56:
                case 0x4E:
                case 0x5E:
                    return LogicalShiftRight.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xA0:
                case 0xA4:
                case 0xB4:
                case 0xAC:
                case 0xBC:
                    return LoadY.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xC6:
                case 0xD6:
                case 0xCE:
                case 0xDE:
                    return DecC.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xC0:
                case 0xC4:
                case 0xCC:
                    return CompareYRegister.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xE0:
                case 0xE4:
                case 0xEC:
                    return CompareXRegister.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xE6:
                case 0xF6:
                case 0xEE:
                case 0xFE:
                    return IncC.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x00:
                    return null; // TODO: Break????
                case 0x40:
                    return ReturnFromInterrupt.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x60:
                    return ReturnSubroutine.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x4C:
                case 0x6C:
                    return JumpLocation.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x20:
                    return JumpSubroutine.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xEA:
                    return NoOp.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x50: return BranchOverflowClear.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x70: return BranchOverflowSet.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x90: return BranchCarryClear.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xB0: return BranchCarrySet.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x18: return ClearCarryFlag.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x38: return SetCarryFlag.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x58: return ClearInterruptDisable.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xB8: return ClearOverflowFlag.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xF8: return SetDecimalFlag.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xAA: return TransferAccX.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x8A: return TransferXAcc.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xCA: return DecX.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xE8: return IncX.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xA8: return TransferAccY.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x98: return TransferYAcc.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x88: return DecY.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xC8: return IncY.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x9A: return TransferXStack.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0xBA: return TransferStackX.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x48: return PushAccumulatorStack.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x68: return PullStackAccumulator.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x08: return PushStatusStack.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                case 0x28: return PullStackStatus.BuildFromBytes(registers, memory, opcode, arg0, arg1);
                //                    BPL(Branch on PLus)           case 0x10: TODO: Required??
                //                  BMI(Branch on MInus)          case 0x30:TODO: Required??
                //                BNE(Branch on Not Equal)      case 0xD0:TODO: Required??
                //              BEQ(Branch on EQual)          case 0xF0:TODO: Required??


                default:
                    {
                        // TODO: Implement.
                        NesLogger.Log("RealInstructionReader::ReadInstruction - Unexpected opcode found.");
                        return new Optional<Instruction>();
                    }
            }
        }
    }
}
