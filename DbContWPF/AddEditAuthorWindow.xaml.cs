using System.Windows;
using DbContWPF.Data;
using DbContWPF.Models;


namespace DbContWPF
{
    public partial class AddEditAuthorWindow : Window
    {
        private ApplicationDbContext _context;
        private Author? _author;
        public AddEditAuthorWindow(ApplicationDbContext context)
        {
            InitializeComponent();
            _context = context;
        }
        public AddEditAuthorWindow(ApplicationDbContext context, Author author)
        {
            InitializeComponent();
            _context = context;
            _author = author;
            NameBox.Text = author.Name;
            LastNameBox.Text = author.LastName;
            BirthDatePicker.SelectedDate = author.BirthDate;
            CountryBox.Text = author.Country;
        }
        private void Save_Click(object sender, EventArgs e) 
        {
            if (_author == null)
            {
                _author = new Author();
                _context.Authors.Add( _author );
            }
            _author.Name = NameBox.Text;
            _author.LastName = LastNameBox.Text;
            _author.BirthDate = BirthDatePicker.SelectedDate ?? System.DateTime.Now;
            _author.Country = CountryBox.Text;
            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}
