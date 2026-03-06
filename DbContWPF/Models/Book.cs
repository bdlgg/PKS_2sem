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
        public List<Author> Authors { get; set; } = new();
        public List<Genre> Genres { get; set; } = new();
        public string AuthorsDisplay
        {
            get { return string.Join(", ", Authors.Select(a => a.LastName)); }
        }
        public string GenresDisplay
        {
            get { return string.Join(", ", Genres.Select(g => g.Name)); }
        }
    }
}
