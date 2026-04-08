using System.ComponentModel.DataAnnotations;

namespace MiniProjectSQL.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Giá sản phẩm")]
        public double Price { get; set; }

    }
}
