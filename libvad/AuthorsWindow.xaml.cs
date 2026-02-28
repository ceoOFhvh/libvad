using System;
using System.Linq;
using System.Windows;
using libvad.Models;
using libvad.Data;

namespace libvad
{
    public partial class AuthorsWindow : Window
    {
        public AuthorsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using var context = new LibraryContext();
            DgAuthors.ItemsSource = context.Authors.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new AuthorWindow(null);
            if (win.ShowDialog() == true)
                LoadData();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgAuthors.SelectedItem is Author author)
            {
                var win = new AuthorWindow(author);
                if (win.ShowDialog() == true)
                    LoadData();
            }
            else
                MessageBox.Show("Выберите автора для редактирования");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgAuthors.SelectedItem is Author author)
            {
                if (MessageBox.Show($"Удалить автора {author.FirstName} {author.LastName}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using var context = new LibraryContext();
                    context.Authors.Remove(author);
                    context.SaveChanges();
                    LoadData();
                }
            }
            else
                MessageBox.Show("Выберите автора для удаления");
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}