using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Faculty
{
    public string Abbreviation { get; set; } = null!;

    public string? Name { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
