using System.ComponentModel.DataAnnotations;

namespace GalleryBusiness.Entities;

public class Category
{
    [Key]
    public int ID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsDeleted { get; set; } = false;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
