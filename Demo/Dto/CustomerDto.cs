using Demo.Models;
using System.ComponentModel.DataAnnotations;

namespace Demo.Dto
{
    public class CustomerDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }
        [Phone]


        public string Phone { get; set; }
        public ICollection<ArtPieceDto>? ArtPieces { get; set; }
       

    }
}
