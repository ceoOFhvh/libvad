using System.Windows;
using libvad.Models;
using libvad.Data;

namespace libvad
{
    public partial class GenreWindow : Window
    {
        private Genre _genre;
        private bool _isNew;

        public GenreWindow(Genre? genre)
        {
            InitializeComponent();
            _genre = genre ?? new Genre();
            _isNew = genre == null;
            LoadData();
        }

        private void LoadData()
        {
            if (!_isNew)
            {
                TxtName.Text = _genre.Name;
                TxtDescription.Text = _genre.Description;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtName.Text))
                {
                    MessageBox.Show("Название жанра обязательно");
                    return;
                }

                _genre.Name = TxtName.Text;
                _genre.Description = TxtDescription.Text;

                using var context = new LibraryContext();
                if (_isNew)
                    context.Genres.Add(_genre);
                else
                    context.Genres.Update(_genre);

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