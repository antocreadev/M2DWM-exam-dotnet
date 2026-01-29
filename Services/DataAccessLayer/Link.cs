using System;
using System.Collections.Generic;

namespace Services.DataAccessLayer;

public partial class Link
{
    public int LinkId { get; set; }

    public string AssociatedFunctoidName { get; set; } = null!;

    public int ProjectId { get; set; }

    public virtual ICollection<Field> FieldLinkIdIfInputNavigations { get; set; } = new List<Field>();

    public virtual ICollection<Field> FieldLinkIdIfOutputNavigations { get; set; } = new List<Field>();

    public virtual Project Project { get; set; } = null!;
}
