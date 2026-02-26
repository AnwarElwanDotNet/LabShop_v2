using System.ComponentModel.DataAnnotations;

namespace LapShop;

public class CategoryVM
{
    public int CategoryId { get; set; }
    [Required]
    public string CategoryName { get; set; }

    public bool ShowInHomePage { get; set; }

    public IFormFile? Image { get; set; } // للصورة
}
