using GalleryBusiness;
using GalleryBusiness.Entities;

namespace GalleryUI;

public static class DataSeeder
{
    public static void Seed(LibraryDbContext db)
    {
        // Seed Categories
        if (!db.Categories.Any())
        {
            db.Categories.AddRange(
                new Category { Name = "Programming", Description = "Books about software development" },
                new Category { Name = "Literature", Description = "Classic and modern literature" },
                new Category { Name = "Science", Description = "Scientific research and education" },
                new Category { Name = "Mathematics", Description = "Math and applied sciences" }
            );
            db.SaveChanges();
        }

        // Seed Users
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User { FullName = "System Admin", Email = "admin@fpt.edu.vn", Password = "admin123", Role = "Admin" },
                new User { FullName = "Nguyễn Văn A", Email = "student1@fpt.edu.vn", Password = "student123", Role = "Student" },
                new User { FullName = "Trần Thị B", Email = "student2@fpt.edu.vn", Password = "student123", Role = "Student" }
            );
            db.SaveChanges();
        }

        // Seed Books
        if (!db.Books.Any())
        {
            var progCat = db.Categories.First(c => c.Name == "Programming");
            var litCat = db.Categories.First(c => c.Name == "Literature");
            var sciCat = db.Categories.First(c => c.Name == "Science");

            db.Books.AddRange(
                new Book { Title = "C# in Depth", Author = "Jon Skeet", ISBN = "9781617294532", Quantity = 5, CategoryID = progCat.ID, Description = "The best book to master C#." },
                new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", Quantity = 3, CategoryID = progCat.ID, Description = "A handbook of agile software craftsmanship." },
                new Book { Title = "Design Patterns", Author = "Gang of Four", ISBN = "9780201633610", Quantity = 2, CategoryID = progCat.ID, Description = "Reusable OO software patterns." },
                new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "9780743273565", Quantity = 4, CategoryID = litCat.ID, Description = "A classic American novel." },
                new Book { Title = "A Brief History of Time", Author = "Stephen Hawking", ISBN = "9780553380163", Quantity = 3, CategoryID = sciCat.ID, Description = "Exploring the universe and time." },
                new Book { Title = "ASP.NET Core in Action", Author = "Andrew Lock", ISBN = "9781617298301", Quantity = 0, CategoryID = progCat.ID, Description = "Building web apps with ASP.NET Core." }
            );
            db.SaveChanges();
        }
    }
}
