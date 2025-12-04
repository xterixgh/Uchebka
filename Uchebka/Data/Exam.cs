using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Exam
{
    public DateOnly Date { get; set; }

    public int DisciplineCode { get; set; }

    public int RegNumber { get; set; }

    public int? TabNumber { get; set; }

    public string? Classroom { get; set; }

    public int? Grade { get; set; }

    public virtual Discipline DisciplineCodeNavigation { get; set; } = null!;

    public virtual Student1 RegNumberNavigation { get; set; } = null!;

    public virtual Employee? TabNumberNavigation { get; set; }
}
