using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyApp2.Models;

public partial class Books2Context : DbContext
{
    public Books2Context()
    {
    }

    public Books2Context(DbContextOptions<Books2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Bookfeedback> Bookfeedbacks { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Favoritebook> Favoritebooks { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    public virtual DbSet<Useraccount> Useraccounts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Books2;Username=postgres;Password=Abcd@0392289#@");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.Authorid).HasName("author_pkey");

            entity.ToTable("author");

            entity.Property(e => e.Authorid).HasColumnName("authorid");
            entity.Property(e => e.Authorname)
                .HasMaxLength(255)
                .HasColumnName("authorname");
            entity.Property(e => e.Nationality)
                .HasMaxLength(100)
                .HasColumnName("nationality");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Bookid).HasName("book_pkey");

            entity.ToTable("book");

            entity.Property(e => e.Bookid).HasColumnName("bookid");
            entity.Property(e => e.Authorid).HasColumnName("authorid");
            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Imagepath)
                .HasMaxLength(255)
                .HasColumnName("imagepath");
            entity.Property(e => e.Isbn)
                .HasMaxLength(20)
                .HasColumnName("isbn");
            entity.Property(e => e.Language)
                .HasMaxLength(50)
                .HasColumnName("language");
            entity.Property(e => e.Pages).HasColumnName("pages");
            entity.Property(e => e.Publisherid).HasColumnName("publisherid");
            entity.Property(e => e.Publishyear).HasColumnName("publishyear");
            entity.Property(e => e.Status)
                .HasDefaultValue(1)
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");

            entity.HasOne(d => d.Author).WithMany(p => p.Books)
                .HasForeignKey(d => d.Authorid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("book_authorid_fkey");

            entity.HasOne(d => d.Category).WithMany(p => p.Books)
                .HasForeignKey(d => d.Categoryid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("book_categoryid_fkey");

            entity.HasOne(d => d.Publisher).WithMany(p => p.Books)
                .HasForeignKey(d => d.Publisherid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("book_publisherid_fkey");
        });

        modelBuilder.Entity<Bookfeedback>(entity =>
        {
            entity.HasKey(e => e.Feedbackid).HasName("bookfeedback_pkey");

            entity.ToTable("bookfeedback");

            entity.Property(e => e.Feedbackid).HasColumnName("feedbackid");
            entity.Property(e => e.Bookid).HasColumnName("bookid");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Book).WithMany(p => p.Bookfeedbacks)
                .HasForeignKey(d => d.Bookid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("bookfeedback_bookid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Bookfeedbacks)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("bookfeedback_userid_fkey");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Categoryid).HasName("category_pkey");

            entity.ToTable("category");

            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Categoryname)
                .HasMaxLength(100)
                .HasColumnName("categoryname");
        });

        modelBuilder.Entity<Favoritebook>(entity =>
        {
            entity.HasKey(e => e.Favoriteid).HasName("favoritebooks_pkey");

            entity.ToTable("favoritebooks");

            entity.Property(e => e.Favoriteid).HasColumnName("favoriteid");
            entity.Property(e => e.Bookid).HasColumnName("bookid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Book).WithMany(p => p.Favoritebooks)
                .HasForeignKey(d => d.Bookid)
                .HasConstraintName("favoritebooks_bookid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Favoritebooks)
                .HasForeignKey(d => d.Userid)
                .HasConstraintName("favoritebooks_userid_fkey");
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(e => e.Publisherid).HasName("publisher_pkey");

            entity.ToTable("publisher");

            entity.Property(e => e.Publisherid).HasColumnName("publisherid");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.Publishername)
                .HasMaxLength(255)
                .HasColumnName("publishername");
        });

        modelBuilder.Entity<Useraccount>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("useraccount_pkey");

            entity.ToTable("useraccount");

            entity.HasIndex(e => e.Username, "useraccount_username_key").IsUnique();

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Fullname)
                .HasMaxLength(255)
                .HasColumnName("fullname");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasColumnName("role");
            entity.Property(e => e.Status)
                .HasDefaultValue(1)
                .HasColumnName("status");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
