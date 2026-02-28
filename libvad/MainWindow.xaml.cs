using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using libvad.Models;
using libvad.Data;

namespace libvad
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Создаем базу данных если не существует
            using var context = new LibraryContext();
            context.Database.EnsureCreated();

            LoadData();
            LoadFilters();
        }

        private void LoadData(string search = "", int? authorId = null, int? genreId = null)
        {
            using var context = new LibraryContext();
            var query = context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(b => b.Title.Contains(search));

            if (authorId.HasValue && authorId.Value != 0)
                query = query.Where(b => b.AuthorId == authorId.Value);

            if (genreId.HasValue && genreId.Value != 0)
                query = query.Where(b => b.GenreId == genreId.Value);

            DgBooks.ItemsSource = query.ToList();
        }

        private void LoadFilters()
        {
            using var context = new LibraryContext();

            var genres = context.Genres.ToList();
            CmbGenre.ItemsSource = genres;
            CmbGenre.DisplayMemberPath = "Name";
            CmbGenre.SelectedValuePath = "Id";

            var authors = context.Authors.ToList();
            CmbAuthor.ItemsSource = authors;
            CmbAuthor.DisplayMemberPath = "LastName";
            CmbAuthor.SelectedValuePath = "Id";
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            int? authorId = CmbAuthor.SelectedValue != null ?
                Convert.ToInt32(CmbAuthor.SelectedValue) : (int?)null;
            int? genreId = CmbGenre.SelectedValue != null ?
                Convert.ToInt32(CmbGenre.SelectedValue) : (int?)null;

            LoadData(TxtSearch.Text, authorId, genreId);
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Clear();
            CmbAuthor.SelectedIndex = -1;
            CmbGenre.SelectedIndex = -1;
            LoadData();
        }

        private void BtnAddBook_Click(object sender, RoutedEventArgs e)
        {
            var win = new BookWindow(null);
            if (win.ShowDialog() == true)
            {
                LoadData();
                LoadFilters();
            }
        }

        private void BtnEditBook_Click(object sender, RoutedEventArgs e)
        {
            if (DgBooks.SelectedItem is Book book)
            {
                var win = new BookWindow(book);
                if (win.ShowDialog() == true)
                {
                    LoadData();
                    LoadFilters();
                }
            }
            else
                MessageBox.Show("Выберите книгу для редактирования");
        }

        private void BtnDeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (DgBooks.SelectedItem is Book book)
            {
                if (MessageBox.Show($"Удалить книгу \"{book.Title}\"?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using var context = new LibraryContext();
                    context.Books.Remove(book);
                    context.SaveChanges();
                    LoadData();
                }
            }
            else
                MessageBox.Show("Выберите книгу для удаления");
        }

        private void BtnAuthors_Click(object sender, RoutedEventArgs e)
        {
            new AuthorsWindow().ShowDialog();
            LoadFilters();
            LoadData();
        }

        private void BtnGenres_Click(object sender, RoutedEventArgs e)
        {
            new GenresWindow().ShowDialog();
            LoadFilters();
            LoadData();
        }
    }
}