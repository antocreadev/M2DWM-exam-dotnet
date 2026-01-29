using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataContracts
{
    public class Project
    {
        public Int32 ProjectId { get; set; }
        public String ProjectName { get; set; } = String.Empty;

        public String SourceFileName { get; set; } = String.Empty;
        public String TargetFileName { get; set; } = String.Empty;

        public byte[]? SourceFileBytes { get; set; } = null;

        public List<Link>? Links { get; set; }
    }
}
