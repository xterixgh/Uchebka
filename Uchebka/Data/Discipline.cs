using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Discipline
{
    public int Code { get; set; }

    public int? Volume { get; set; }

    public string? Name { get; set; }

    public string? Executor { get; set; }

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual Department? ExecutorNavigation { get; set; }

    public virtual ICollection<Specialty> SpecialtyNumbers { get; set; } = new List<Specialty>();
}
