using System.ComponentModel.DataAnnotations;

namespace Demo1.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } =string.Empty;
        [Required, EmailAddress]        
        public string Email { get; set; }=string.Empty;
        [Required,Phone]                 
        public string Phone { get; set; } = string.Empty;


        public ICollection<ArtPiece>? ArtPieces { get; set; }


        public LoyaltyCard? LoyaltyCard { get; set; }


    }
}
