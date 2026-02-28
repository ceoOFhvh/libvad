using System;
using System.Windows;
using libvad.Models;
using libvad.Data;

namespace libvad
{
    public partial class AuthorWindow : Window
    {
        private Author _author;
        private bool _isNew;

        public AuthorWindow(Author? author)
        {
            InitializeComponent();
            _author = author ?? new Author();
            _isNew = author == null;
            LoadData();
        }

        private void LoadData()
        {
            if (!_isNew)
            {
                TxtFirstName.Text = _author.FirstName;
                TxtLastName.Text = _author.LastName;
                DpBirthDate.SelectedDate = _author.BirthDate;
                TxtCountry.Text = _author.Country;
            }
            else
            {
                DpBirthDate.SelectedDate = DateTime.Now;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(TxtLastName.Text))
                {
                    MessageBox.Show("Имя и фамилия обязательны");
                    return;
                }

                _author.FirstName = TxtFirstName.Text;
                _author.LastName = TxtLastName.Text;
                _author.BirthDate = DpBirthDate.SelectedDate ?? DateTime.Now;
                _author.Country = TxtCountry.Text;

                using var context = new LibraryContext();
                if (_isNew)
                    context.Authors.Add(_author);
                else
                    context.Authors.Update(_author);

                context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}