using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class BorrowService
{
    private readonly IBorrowRecordRepository _borrowRepository;
    private readonly IBookRepository _bookRepository;

    public BorrowService(IBorrowRecordRepository borrowRepository, IBookRepository bookRepository)
    {
        _borrowRepository = borrowRepository;
        _bookRepository = bookRepository;
    }

    public async Task<string> BorrowBookAsync(int userId, int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null) return "Không tìm thấy sách.";
        if (book.Quantity <= 0) return "Sách đã hết, không thể mượn.";

        var existing = await _borrowRepository.GetActiveBorrowRecordAsync(userId, bookId);
        if (existing != null) return "Bạn đang mượn cuốn sách này, vui lòng trả trước khi mượn lại.";

        var record = new BorrowRecord
        {
            UserID = userId,
            BookID = bookId,
            BorrowDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            Returned = false
        };

        book.Quantity--;
        book.Status = book.Quantity == 0 ? "OutOfStock" : "Available";
        _bookRepository.Update(book);

        await _borrowRepository.AddAsync(record);
        await _borrowRepository.SaveChangesAsync();
        return "Success";
    }

    public async Task<string> ReturnBookAsync(int userId, int bookId)
    {
        var record = await _borrowRepository.GetActiveBorrowRecordAsync(userId, bookId);
        if (record == null) return "Không tìm thấy bản ghi mượn.";

        record.Returned = true;
        record.ActualReturnDate = DateTime.Now;
        _borrowRepository.Update(record);

        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book != null)
        {
            book.Quantity++;
            book.Status = "Available";
            _bookRepository.Update(book);
        }

        await _borrowRepository.SaveChangesAsync();
        return "Success";
    }

    public async Task<IEnumerable<BorrowRecord>> GetUserBorrowsAsync(int userId)
    {
        return await _borrowRepository.GetActiveBorrowsByUserAsync(userId);
    }

    public async Task<IEnumerable<BorrowRecord>> GetAllUserBorrowsAsync(int userId)
    {
        return await _borrowRepository.GetAllBorrowsByUserAsync(userId);
    }

    public async Task<IEnumerable<BorrowRecord>> GetAllBorrowRecordsAsync()
    {
        return await _borrowRepository.GetAllBorrowRecordsAsync();
    }
}
