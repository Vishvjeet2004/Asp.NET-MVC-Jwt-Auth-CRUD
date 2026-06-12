using System.ComponentModel.DataAnnotations;

namespace FirstMVCWebApp.Dto   // 👈 YE LINE ADD KARO
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Color { get; set; }
    }
}