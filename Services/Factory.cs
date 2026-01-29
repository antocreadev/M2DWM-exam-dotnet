using Services.Core;
using ServicesContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public static class Factory
    {
        static Factory()
        {
            var afn = "AssemblyFileName".GetAppSettingsValueFor()!;
            var cn = "ClassName".GetAppSettingsValueFor()!;

            Instance = Activator.CreateInstance(afn, cn)?.Unwrap() as AbstractProjectServices;
        }

        public static AbstractProjectServices? Instance { get; set; }
    }
}
