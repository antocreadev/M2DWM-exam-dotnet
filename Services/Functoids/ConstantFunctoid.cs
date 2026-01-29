using DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Functoids
{
    public class ConstantFunctoid : Functoid
    {
        public override void CheckAllParametersConsistency()
        {
            if (Parameters == null || Parameters.Count() != 1)
            {
                throw new ApplicationException($"{GetType().Name} class needs only one and exactly one parameter in its collection");
            }
        }

        public override void Compute()
        {
            CheckAllParametersConsistency();
        }
    }
}
