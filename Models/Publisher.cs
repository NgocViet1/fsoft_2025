using System;
using System.Collections.Generic;

namespace MyApp2.Models;

public partial class Publisher
{
    public int Publisherid { get; set; }

    public string Publishername { get; set; } = null!;

    public string? Address { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
