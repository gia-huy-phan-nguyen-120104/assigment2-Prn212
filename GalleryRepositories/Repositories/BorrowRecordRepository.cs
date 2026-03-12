using GalleryBusiness;
using GalleryBusiness.Entities;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Repositories;

public class BorrowRecordRepository : GenericRepository<BorrowRecord>, IBorrowRecordRepository
{
    public BorrowRecordRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<BorrowRecord>> GetActiveBorrowsByUserAsync(int userId)
    {
        return await _dbSet
            .Include(b => b.Book)
            .Where(b => b.UserID == userId && !b.Returned)
            .ToListAsync();
    }

    public async Task<IEnumerable<BorrowRecord>> GetAllBorrowsByUserAsync(int userId)
    {
        return await _dbSet
            .Include(b => b.Book)
            .Where(b => b.UserID == userId)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<BorrowRecord>> GetAllBorrowRecordsAsync()
    {
        return await _dbSet
            .Include(b => b.Book)
            .Include(b => b.User)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
    }

    public async Task<BorrowRecord?> GetActiveBorrowRecordAsync(int userId, int bookID)
    {
        return await _dbSet.FirstOrDefaultAsync(b => b.UserID == userId && b.BookID == bookID && !b.Returned);
    }
}
