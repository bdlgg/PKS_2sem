using System.Linq;
using System.Windows;
using DbContWPF.Data;
using DbContWPF.Models;
using Microsoft.EntityFrameworkCore;

namespace DbContWPF
{
    public partial class AddEditBookWindow : Window
    {
        private Book? _book;
        private ApplicationDbContext _context;
        public AddEditBookWindow(ApplicationDbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }
        public AddEditBookWindow(ApplicationDbContext context, Book book)
        {
            InitializeComponent();
            _context = context;
            _book = book;
            LoadData();
            FillFields();
        }
        private void LoadData() 
        {
            AuthorBox.ItemsSource = _context.Authors.ToList();
            GenreBox.ItemsSource = _context.Genres.ToList();
        }
        private void FillFields()
        {
            if (_book != null)
            {
                TitleBox.Text = _book.Title;
                YearBox.Text = _book.PublishYear.ToString();
                IsbnBox.Text = _book.ISBN;
                QuantityBox.Text = _book.QuantityInStock.ToString();

                AuthorBox.SelectedItem = AuthorBox.Items.Cast<Author>().FirstOrDefault(a => a.Id == _book.AuthorId);
                GenreBox.SelectedItem = GenreBox.Items.Cast<Genre>().FirstOrDefault(g => g.Id == _book.GenreId);
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        { 
            if (_book == null)
            {
                _book = new Book();
                _context.Books.Add(_book);
            }
            _book.Title = TitleBox.Text;
            _book.PublishYear = int.Parse(YearBox.Text);
            _book.ISBN = IsbnBox.Text;
            _book.QuantityInStock = int.Parse(QuantityBox.Text);
            _book.AuthorId = (AuthorBox.SelectedItem as Author)!.Id;
            _book.GenreId = (GenreBox.SelectedItem as Genre)!.Id;
            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}
