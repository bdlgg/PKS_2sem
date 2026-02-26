using System.ComponentModel.DataAnnotations;

namespace DbContWPF.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        public DateTime BirthDate {  get; set; }

        [MaxLength(100)]
        public string Country { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
