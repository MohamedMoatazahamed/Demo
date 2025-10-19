using Demo.Models;
using System.ComponentModel.DataAnnotations;

namespace Demo.Dto
{
    public class CategoryDto
    {
        [Required]
        public string Name { get; set; }
       
    }
}
