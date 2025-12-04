using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class Academic
{
    public string Fullname { get; set; } = null!;

    public DateOnly? Dateofbirthday { get; set; }

    public string? Specialization { get; set; }

    public int? Yearofrankassignment { get; set; }
}
