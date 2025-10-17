using System;
using System.Collections.Generic;

namespace MyApp2.Models;

public partial class Book
{
    public int Bookid { get; set; }

    public string Title { get; set; } = null!;

    public int? Publishyear { get; set; }

    public int? Pages { get; set; }

    public string? Description { get; set; }

    public int? Authorid { get; set; }

    public int? Categoryid { get; set; }

    public int? Publisherid { get; set; }

    public string? Imagepath { get; set; }

    public int? Status { get; set; }

    public string? Isbn { get; set; }

    public string? Language { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual Author? Author { get; set; }

    public virtual ICollection<Bookfeedback> Bookfeedbacks { get; set; } = new List<Bookfeedback>();

    public virtual Category? Category { get; set; }

    public virtual ICollection<Favoritebook> Favoritebooks { get; set; } = new List<Favoritebook>();

    public virtual Publisher? Publisher { get; set; }
}
