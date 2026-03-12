using GalleryBusiness;
using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Book>> GetAllWithCategoryAsync()
    {
        return await _dbSet
            .Include(b => b.Category)
            .Where(b => !b.IsDeleted)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<IEnumerable<Book>> SearchBooksAsync(string? title, string? author, string? category)
    {
        var query = _dbSet.Include(b => b.Category).Where(b => !b.IsDeleted).AsQueryable();

        if (!string.IsNullOrEmpty(title))
            query = query.Where(b => b.Title.Contains(title));

        if (!string.IsNullOrEmpty(author))
            query = query.Where(b => b.Author.Contains(author));

        if (!string.IsNullOrEmpty(category))
            query = query.Where(b => b.Category != null && b.Category.Name.Contains(category));

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _context.Categories.Where(c => !c.IsDeleted).OrderBy(c => c.Name).ToListAsync();
    }
}
