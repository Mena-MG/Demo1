using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Models
{

    [Index(nameof(CardNumber), IsUnique = true)]

    public class LoyaltyCard
    {

        [Key]
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; } = string.Empty;
        public decimal Balance { get; set; }

        public Customer? Customer { get; set; }
         public int? CustomerId { get; set; }

    }
}
