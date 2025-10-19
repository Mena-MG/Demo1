
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Demo1.DTOs
{
    public class ArtPieceCreateDto
    {
        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? Description { get; set; }
        [Required, Range(1, int.MaxValue)]
        public decimal Price { get; set; }
        public int CustomerId { get; set; }
        public List<int> CategoryIds { get; set; } = new List<int>();
    }

    public class ArtPieceReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CustomerInArtPieceReadDto? Customer { get; set; }
        public ICollection<CategoryReadDto>? Categories { get; set; }
    }

    public class ArtPieceUpdateDto
    {
        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? Description { get; set; }
        [Range(1, int.MaxValue)]
        public decimal? Price { get; set; }
    }

    public class CustomerInArtPieceReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
