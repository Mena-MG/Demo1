using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;

namespace Demo1.Models
{
    public class ArtPiece
    {



        [Key]
        public int Id { get; set; }
        [Required,MaxLength(150)]
        public string Title { get; set; } =string.Empty;
        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(1,int.MaxValue,ErrorMessage = "price must be positive  ")]
        public decimal Price { get; set; }


        public Customer? Customer { get; set; }

        public int CustomerId { set; get; } 


        public ICollection<Category>? Categories { get; set; }





    }
}
