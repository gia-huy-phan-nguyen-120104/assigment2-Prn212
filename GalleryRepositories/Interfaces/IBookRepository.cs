using GalleryBusiness.Entities;

namespace GalleryRepositories.Interfaces;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<IEnumerable<Book>> GetAllWithCategoryAsync();
    Task<IEnumerable<Book>> SearchBooksAsync(string? title, string? author, string? category);
    Task<IEnumerable<Category>> GetCategoriesAsync();
}
