using DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesContracts
{
    public abstract class AbstractProjectServices
    {
        public abstract void Save(List<Project> projets);

        public abstract List<Project>? GetAll();
    }
}
