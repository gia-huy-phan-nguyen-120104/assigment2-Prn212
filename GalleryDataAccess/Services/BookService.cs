using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class BookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<Book>> GetAllBooksWithCategoryAsync()
    {
        return await _bookRepository.GetAllWithCategoryAsync();
    }

    public async Task<IEnumerable<Book>> SearchBooksAsync(string? title, string? author, string? category)
    {
        return await _bookRepository.SearchBooksAsync(title, author, category);
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        return await _bookRepository.GetCategoriesAsync();
    }

    public async Task AddBookAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Tiêu đề không được trống.");
        if (string.IsNullOrWhiteSpace(book.Author)) throw new ArgumentException("Tác giả không được trống.");
        if (string.IsNullOrWhiteSpace(book.ISBN)) throw new ArgumentException("ISBN không được trống.");
        if (book.Quantity < 0) throw new ArgumentException("Số lượng phải >= 0.");

        book.Status = book.Quantity > 0 ? "Available" : "OutOfStock";
        await _bookRepository.AddAsync(book);
        await _bookRepository.SaveChangesAsync();
    }

    public async Task UpdateBookAsync(Book book)
    {
        book.Status = book.Quantity > 0 ? "Available" : "OutOfStock";
        _bookRepository.Update(book);
        await _bookRepository.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book != null)
        {
            book.IsDeleted = true; // Soft delete
            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();
        }
    }
}
