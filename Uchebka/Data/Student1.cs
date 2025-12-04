using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Student1
{
    public int RegNumber { get; set; }

    public string? SpecialtyNumber { get; set; }

    public string? LastName { get; set; }

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual Specialty? SpecialtyNumberNavigation { get; set; }
}
