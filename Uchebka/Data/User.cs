using System;
using System.Collections.Generic;

namespace Uchebka.Data;

public partial class User
{
    public int Id { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public string? Role { get; set; }
}
