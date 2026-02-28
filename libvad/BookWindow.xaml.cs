using System;
using System.Linq;
using System.Windows;
using libvad.Models;
using libvad.Data;

namespace libvad
{
    public partial class BookWindow : Window
    {
        private Book _book;
        private bool _isNew;

        public BookWindow(Book? book)
        {
            InitializeComponent();
            _book = book ?? new Book();
            _isNew = book == null;
            LoadData();
        }

        private void LoadData()
        {
            using var context = new LibraryContext();
            CmbAuthor.ItemsSource = context.Authors.ToList();
            CmbAuthor.DisplayMemberPath = "LastName";
            CmbAuthor.SelectedValuePath = "Id";
            CmbGenre.ItemsSource = context.Genres.ToList();
            CmbGenre.DisplayMemberPath = "Name";
            CmbGenre.SelectedValuePath = "Id";

            if (!_isNew)
            {
                TxtTitle.Text = _book.Title;
                CmbAuthor.SelectedValue = _book.AuthorId;
                CmbGenre.SelectedValue = _book.GenreId;
                TxtYear.Text = _book.PublishYear.ToString();
                TxtISBN.Text = _book.ISBN;
                TxtQuantity.Text = _book.QuantityInStock.ToString();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _book.Title = TxtTitle.Text;
                _book.AuthorId = (int)CmbAuthor.SelectedValue;
                _book.GenreId = (int)CmbGenre.SelectedValue;
                _book.PublishYear = int.Parse(TxtYear.Text);
                _book.ISBN = TxtISBN.Text;
                _book.QuantityInStock = int.Parse(TxtQuantity.Text);

                using var context = new LibraryContext();
                if (_isNew)
                    context.Books.Add(_book);
                else
                    context.Books.Update(_book);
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