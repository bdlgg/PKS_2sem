using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DbContWPF.Data;
using Microsoft.EntityFrameworkCore;

namespace DbContWPF
{
    public partial class MainWindow : Window
    {
        private ApplicationDbContext _context = new ApplicationDbContext();
        public MainWindow()
        {
            InitializeComponent();
            LoadFilters();
            LoadBooks();
        }
        private void LoadFilters()
        {
            var authors = _context.Authors.ToList();
            authors.Insert(0, new Models.Author { Id = 0, LastName = "Все авторы" });
            FilterAuthorBox.ItemsSource = authors;
            FilterAuthorBox.DisplayMemberPath = "LastName";
            FilterAuthorBox.SelectedIndex = 0;
            var genres = _context.Genres.ToList();
            genres.Insert(0, new Models.Genre { Id = 0, Name = "Все Жанры" });
            FilterGenreBox.ItemsSource = genres;
            FilterGenreBox.DisplayMemberPath = "Name";
            FilterGenreBox.SelectedIndex = 0;
        }
        private void LoadBooks()
        {
            BooksGrid.ItemsSource = _context.Books.Include(b => b.Authors).Include(b => b.Genres).ToList();
        }
        
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditBookWindow(_context);
            if (window.ShowDialog() == true)
            {
                LoadBooks();
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Models.Book selectedBook)
            {
                _context.Books.Remove(selectedBook);
                _context.SaveChanges();
                LoadBooks();
            }
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Models.Book selectedBook)
            {
                var window = new AddEditBookWindow(_context, selectedBook);
                if (window.ShowDialog() == true)
                {
                    LoadBooks();
                }
            }
        }
        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            var query = _context.Books.Include(b => b.Authors).Include(b => b.Genres).AsQueryable();
            if (FilterAuthorBox.SelectedItem is Models.Author author && author.Id != 0)
                query = query.Where(b => b.Authors.Any(a => a.Id == author.Id));
            
            if (FilterGenreBox.SelectedItem is Models.Genre genre && genre.Id != 0) 
                query = query.Where(b => b.Genres.Any(g => g.Id == genre.Id));
            
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                query = query.Where(b => b.Title.ToLower().Contains(SearchBox.Text.ToLower()));
            BooksGrid.ItemsSource = query.ToList();
        }
        private void OpenAuthors_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorsWindow(_context);
            window.ShowDialog();
            LoadFilters();
            LoadBooks();
        }
        private void OpenGenres_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenresWindow(_context);
            window.ShowDialog();
            LoadFilters();
            LoadBooks();
        }
    }
}