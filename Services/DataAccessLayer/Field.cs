using System;
using System.Collections.Generic;

namespace Services.DataAccessLayer;

public partial class Field
{
    public int FieldId { get; set; }

    public string Name { get; set; } = null!;

    public int? LinkIdIfInput { get; set; }

    public int? LinkIdIfOutput { get; set; }

    public virtual Link? LinkIdIfInputNavigation { get; set; }

    public virtual Link? LinkIdIfOutputNavigation { get; set; }
}
