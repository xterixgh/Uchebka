using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Employee
{
    public int TabNumber { get; set; }

    public string? Code { get; set; }

    public string? LastName { get; set; }

    public string? Position { get; set; }

    public decimal? Salary { get; set; }

    public int? Chief { get; set; }

    public virtual Employee? ChiefNavigation { get; set; }

    public virtual Department? CodeNavigation { get; set; }

    public virtual Departmenthead? Departmenthead { get; set; }

    public virtual Engineer? Engineer { get; set; }

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual ICollection<Employee> InverseChiefNavigation { get; set; } = new List<Employee>();

    public virtual Teacher? Teacher { get; set; }
}
