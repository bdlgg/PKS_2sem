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
            string name = NameBox.Text;
            string lastName = LastNameBox.Text;
            DateTime birthDate = BirthDatePicker.SelectedDate ?? DateTime.Now;
            string country = CountryBox.Text;

            bool exists = _context.Authors.Any(a => a.Name == name && a.LastName == lastName && a.BirthDate == birthDate && a.Country == country && (_author == null || a.Id != _author.Id));
            if (exists)
            {
                MessageBox.Show("Такой автор уже существует");
                return;
            }
            if (_author == null)
            {
                _author = new Author();
                _context.Authors.Add( _author );
            }
            _author.Name = name;
            _author.LastName = lastName;
            _author.BirthDate = birthDate;
            _author.Country = country;
            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}
