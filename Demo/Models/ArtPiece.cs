using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace Demo.Models
{
    public class ArtPiece
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }
     
        [MaxLength(500)]
        public string 	Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        public Customer ?Customer { get; set; }
        [ForeignKey(nameof(Customer))]
        public int ?CustomerID { get; set; }
        public ICollection<Category> ?Categories { get; set; }
    }
}
