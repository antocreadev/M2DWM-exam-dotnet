using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataContracts
{
    public class Link
    {
        public String? AssociatedFunctoidName { get; set; }
        public List<Field>? InputFields { get; set; } = new List<Field>();
        public List<Field> OutputFields { get; set; } = new List<Field>();
    }
}
