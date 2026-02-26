using System.ComponentModel.DataAnnotations;

namespace DbContWPF.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(300)]
        public string Description { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
