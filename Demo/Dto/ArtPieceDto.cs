using Demo.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Demo.Dto
{
    public class ArtPieceDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }

        public int? CustomerID { get; set; }
        public ICollection<CategoryDto>? Categories { get; set; }
    }
}
