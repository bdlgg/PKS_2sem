using System.ComponentModel.DataAnnotations;

namespace DbContWPF.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]

        public string Title { get; set; } = null!;
        
        public int PublishYear { get; set; }

        [Required]
        [MaxLength(13)]
        public string ISBN { get; set; } = null!;

        public int QuantityInStock { get; set; }

        //внешние ключи
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
    }
}
