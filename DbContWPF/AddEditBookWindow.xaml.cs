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

                foreach (var author in _book.Authors)
                {
                    AuthorBox.SelectedItems.Add(author);
                }
                foreach (var genre in _book.Genres)
                {
                    GenreBox.SelectedItems.Add(genre);
                }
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
            if (!int.TryParse(YearBox.Text, out int year)) 
            {
                MessageBox.Show("Год должен быть только числом");
                return;
            }
            _book.PublishYear = year;
            _book.ISBN = IsbnBox.Text;
            if (IsbnBox.Text.Length != 13 || !IsbnBox.Text.All(char.IsDigit))
            {
                MessageBox.Show("ISBN должен состоять из 13 цифр");
                return; 
            }
            if (!int.TryParse(QuantityBox.Text, out int quantity)) 
            {
                MessageBox.Show("Остаток должен быть только числом");
                return;
            }
            if (quantity < 0)
            {
                MessageBox.Show("Остаток на складе не может быть меньше 0");
                return;
            }
            _book.QuantityInStock = quantity;
            _book.Authors.Clear();
            foreach (Author author in AuthorBox.SelectedItems)
            {
                _book.Authors.Add(author);
            }
            _book.Genres.Clear();
            foreach (Genre genre in GenreBox.SelectedItems)
            {
                _book.Genres.Add(genre);
            }
            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}
