using System.Linq;
using System.Windows;
using DbContWPF.Data;
using DbContWPF.Models;

namespace DbContWPF
{
    public partial class AuthorsWindow : Window
    {
        private ApplicationDbContext _context;
        public AuthorsWindow(ApplicationDbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }
        private void LoadAuthors()
        {
            AuthorsGrid.ItemsSource = _context.Authors.ToList();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddEditAuthorWindow(_context);
            if (window.ShowDialog() == true)
                LoadAuthors();
        }
        private void Edit_Click(object sender, RoutedEventArgs e) 
        {
            if (AuthorsGrid.SelectedItem is Author author)
            {
                var window = new AddEditAuthorWindow(_context, author);
                if (window.ShowDialog() == true)
                    LoadAuthors();
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e) 
        {
            if (AuthorsGrid.SelectedItem is Author author)
            {
                _context.Authors.Remove(author);
                _context.SaveChanges();
                LoadAuthors();
            }
        }
    }
}
