using System.Windows;
using DbContWPF.Data;
using DbContWPF.Models;

namespace DbContWPF
{
    public partial class AddEditGenreWindow : Window
    {
        private ApplicationDbContext _context;
        private Genre? _genre;
        public AddEditGenreWindow(ApplicationDbContext context)
        {
            InitializeComponent();
            _context = context;
        }
        public AddEditGenreWindow(ApplicationDbContext context, Genre genre) 
        {
            InitializeComponent();
            _context = context;
            _genre = genre;
            NameBox.Text = genre.Name;
            DescriptionBox.Text = genre.Description;
        }
        private void Save_Click(object sender, EventArgs e) 
        {
            if(_context.Genres.Any(g => g.Name.ToLower() == NameBox.Text.ToLower() && (_genre == null || g.Id != _genre.Id)))
            {
                MessageBox.Show("Жанр с таким именем уже существует");
                return;
            }
            if (_genre == null)
            {
                _genre = new Genre();
                _context.Genres.Add(_genre);
            }
            _genre.Name = NameBox.Text;
            _genre.Description = DescriptionBox.Text;
            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}
