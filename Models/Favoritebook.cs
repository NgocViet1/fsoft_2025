using System;
using System.Collections.Generic;

namespace MyApp2.Models;

public partial class Favoritebook
{
    public int Favoriteid { get; set; }

    public int? Userid { get; set; }

    public int? Bookid { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Book? Book { get; set; }

    public virtual Useraccount? User { get; set; }
}
