using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Specialty
{
    public string Number { get; set; } = null!;

    public string? Direction { get; set; }

    public string? Code { get; set; }

    public virtual Department? CodeNavigation { get; set; }

    public virtual ICollection<Student1> Student1s { get; set; } = new List<Student1>();

    public virtual ICollection<Discipline> DisciplineCodes { get; set; } = new List<Discipline>();
}
