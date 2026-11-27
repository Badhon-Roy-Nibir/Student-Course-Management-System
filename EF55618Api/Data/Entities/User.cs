using System;
using System.Collections.Generic;

namespace EF55618Api.Data.Entities;

public partial class User
{
    public string Username { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;
}
