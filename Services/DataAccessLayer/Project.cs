using System;
using System.Collections.Generic;

namespace Services.DataAccessLayer;

public partial class Project
{
    public int ProjectId { get; set; }

    public string ProjectName { get; set; } = null!;

    public byte[] SourceFileBytes { get; set; } = null!;

    public string SourceFileName { get; set; } = null!;

    public string TargetFileName { get; set; } = null!;

    public virtual ICollection<Link> Links { get; set; } = new List<Link>();
}
