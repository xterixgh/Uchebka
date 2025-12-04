using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Departmenthead
{
    public int TabNumber { get; set; }

    public int? Experience { get; set; }

    public virtual Employee TabNumberNavigation { get; set; } = null!;
}
