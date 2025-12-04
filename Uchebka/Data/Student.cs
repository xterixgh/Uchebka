using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Student
{
    public int Id { get; set; }

    public string LastName { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string School { get; set; } = null!;

    public decimal? Points { get; set; }
}
