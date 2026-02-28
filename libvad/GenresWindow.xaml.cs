using System.Linq;
using System.Windows;
using libvad.Models;
using libvad.Data;

namespace libvad
{
    public partial class GenresWindow : Window
    {
        public GenresWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using var context = new LibraryContext();
            DgGenres.ItemsSource = context.Genres.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new GenreWindow(null);
            if (win.ShowDialog() == true)
                LoadData();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgGenres.SelectedItem is Genre genre)
            {
                var win = new GenreWindow(genre);
                if (win.ShowDialog() == true)
                    LoadData();
            }
            else
                MessageBox.Show("Выберите жанр для редактирования");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgGenres.SelectedItem is Genre genre)
            {
                if (MessageBox.Show($"Удалить жанр \"{genre.Name}\"?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using var context = new LibraryContext();
                    context.Genres.Remove(genre);
                    context.SaveChanges();
                    LoadData();
                }
            }
            else
                MessageBox.Show("Выберите жанр для удаления");
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}