using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GalleryBusiness.Entities;

public class Book
{
    [Key]
    public int ID { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = null!;

    public int? CategoryID { get; set; }

    [Required]
    [MaxLength(20)]
    public string ISBN { get; set; } = null!;

    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageURL { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Available";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsDeleted { get; set; } = false;

    [ForeignKey("CategoryID")]
    public virtual Category? Category { get; set; }

    public virtual ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
