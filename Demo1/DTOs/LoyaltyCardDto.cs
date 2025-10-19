using System.ComponentModel.DataAnnotations;

namespace Demo1.DTOs
{
    public class LoyaltyCardDto
    {
        
        [Required]
        public string? CardNumber { get; set; } = string.Empty;
        public decimal  Balance { get; set; } 


    }
}
