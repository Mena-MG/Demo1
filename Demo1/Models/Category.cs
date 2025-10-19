using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Demo1.Models
{

    [Index(nameof(Name),IsUnique =true)]
    public class Category
    {


        public int Id { get; set; }

[Required]
        public string Name { get; set; } = string.Empty;


        public ICollection<ArtPiece>? ArtPieces { get; set;} = new List<ArtPiece>();
    }
}
