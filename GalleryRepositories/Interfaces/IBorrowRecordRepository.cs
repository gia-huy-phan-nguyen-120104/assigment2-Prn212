using GalleryBusiness.Entities;

namespace GalleryRepositories.Interfaces;

public interface IBorrowRecordRepository : IGenericRepository<BorrowRecord>
{
    Task<IEnumerable<BorrowRecord>> GetActiveBorrowsByUserAsync(int userId);
    Task<IEnumerable<BorrowRecord>> GetAllBorrowsByUserAsync(int userId);
    Task<IEnumerable<BorrowRecord>> GetAllBorrowRecordsAsync();
    Task<BorrowRecord?> GetActiveBorrowRecordAsync(int userId, int bookID);
}
