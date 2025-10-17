using System;
using System.Collections.Generic;

namespace MyApp2.Models;

public partial class Useraccount
{
    public int Userid { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string? Email { get; set; }

    public string? Fullname { get; set; }

    public DateTime? Createdat { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<Bookfeedback> Bookfeedbacks { get; set; } = new List<Bookfeedback>();

    public virtual ICollection<Favoritebook> Favoritebooks { get; set; } = new List<Favoritebook>();
}
