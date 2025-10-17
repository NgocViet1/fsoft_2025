using System;
using System.Collections.Generic;

namespace MyApp2.Models;

public partial class Category
{
    public int Categoryid { get; set; }

    public string Categoryname { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
