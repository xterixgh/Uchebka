using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Department
{
    public string Code { get; set; } = null!;

    public string? Name { get; set; }

    public string? Faculty { get; set; }

    public virtual ICollection<Discipline> Disciplines { get; set; } = new List<Discipline>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Faculty? FacultyNavigation { get; set; }

    public virtual ICollection<Specialty> Specialties { get; set; } = new List<Specialty>();
}
