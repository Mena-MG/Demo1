
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Demo1.DTOs
{
    public class CustomerCreateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, Phone]
        public string Phone { get; set; } = string.Empty;
    }

    public class CustomerReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal TotalAmountSpent { get; set; }
        public LoyaltyCardDto? LoyaltyCard { get; set; }
        public ICollection<ArtPieceReadDto>? ArtPieces { get; set; }
    }

    public class CustomerUpdateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, Phone]
        public string Phone { get; set; } = string.Empty;
    }
}
