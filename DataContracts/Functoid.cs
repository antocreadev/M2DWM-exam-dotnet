using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataContracts
{
    public abstract class Functoid
    {
        public List<String>? Parameters { get; set; } = new List<String>();

        public abstract void CheckAllParametersConsistency();

        public abstract void Compute();
    }
}
