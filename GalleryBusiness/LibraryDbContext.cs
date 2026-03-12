using GalleryBusiness.Entities;
using Microsoft.EntityFrameworkCore;

namespace GalleryBusiness;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<BorrowRecord> BorrowRecords { get; set; }
    public DbSet<Session> Sessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasIndex(e => e.ISBN).IsUnique();
            
            entity.HasOne(d => d.Category)
                .WithMany(p => p.Books)
                .HasForeignKey(d => d.CategoryID)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<BorrowRecord>(entity =>
        {
            entity.HasOne(d => d.Book)
                .WithMany(p => p.BorrowRecords)
                .HasForeignKey(d => d.BookID);

            entity.HasOne(d => d.User)
                .WithMany(p => p.BorrowRecords)
                .HasForeignKey(d => d.UserID);
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasOne(d => d.User)
                .WithMany(p => p.Sessions)
                .HasForeignKey(d => d.UserID)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
