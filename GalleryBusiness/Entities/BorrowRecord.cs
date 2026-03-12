using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GalleryBusiness.Entities;

public class BorrowRecord
{
    [Key]
    public int ID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int BookID { get; set; }

    public DateTime BorrowDate { get; set; } = DateTime.Now;

    public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);

    public DateTime? ActualReturnDate { get; set; }

    public bool Returned { get; set; } = false;

    public string? Notes { get; set; }

    [ForeignKey("UserID")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("BookID")]
    public virtual Book Book { get; set; } = null!;
}
