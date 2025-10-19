using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Demo.Models
{
    [Index (nameof(CardNumber),IsUnique =true)]
    public class LoyaltyCard
    {
        [Key]
        public int Id { get; set; }
        public string 	CardNumber { get; set; }
        public Decimal 	Balance { get; set; }
        public Customer ?Customer { get; set; }
        [ForeignKey(nameof(Customer))]    
        public int ?CustomerId { get; set; }
    }
}
