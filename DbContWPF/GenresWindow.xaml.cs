using System.Windows;
using System.Linq;
using DbContWPF.Data;
using DbContWPF.Models;

namespace DbContWPF
{
    public partial class GenresWindow : Window
    {
        private ApplicationDbContext _context;
        public GenresWindow(ApplicationDbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadGenres();
        }
        private void LoadGenres()
        {
            GenresGrid.ItemsSource = _context.Genres.ToList();
        }
        private void Add_Click(object sender, RoutedEventArgs e) 
        {
            var window = new AddEditGenreWindow(_context);
            if (window.ShowDialog() == true)
                LoadGenres();
        }
        private void Edit_Click(object sender, RoutedEventArgs e) 
        {
            if (GenresGrid.SelectedItem is Genre genre)
            {
                var window = new AddEditGenreWindow(_context, genre);
                if (window.ShowDialog() == true)
                    LoadGenres();
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e) 
        {
            if (GenresGrid.SelectedItem is Genre genre) 
            {
                _context.Genres.Remove(genre);
                _context.SaveChanges();
                LoadGenres();
            }
        }
    }
}
