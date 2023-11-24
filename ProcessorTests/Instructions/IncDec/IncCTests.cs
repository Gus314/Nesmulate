using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nesmulate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcessorTests.Instructions.IncDec
{
    [TestClass]
    public class IncCTests
    {
        CPU cpu = null;

        [TestInitialize]
        public void Setup()
        {
            cpu = new CPU();
        }

        public void IncrementToZero()
        {
            cpu.Memory.Entries[0] = 0xFF;

            // TODO: Implement tests. var increment = new IncC();

        }

        public void IncrementToNegative()
        {

        }

        public void IncrementToPositive()
        {

        }
    }
}
