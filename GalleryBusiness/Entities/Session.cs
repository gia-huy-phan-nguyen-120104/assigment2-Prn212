using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GalleryBusiness.Entities;

public class Session
{
    [Key]
    [MaxLength(50)]
    public string SessionID { get; set; } = null!;

    [Required]
    public int UserID { get; set; }

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime ExpiresAt { get; set; }

    [ForeignKey("UserID")]
    public virtual User User { get; set; } = null!;
}
