using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Demo.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }
        [Phone]

     
        public string Phone { get; set; }
        [JsonIgnore]
        public ICollection<ArtPiece>? ArtPieces { get; set; }
        public LoyaltyCard ?LoyaltyCard { get; set; }    

    }
}
