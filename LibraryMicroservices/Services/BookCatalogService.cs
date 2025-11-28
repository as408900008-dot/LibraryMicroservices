using System;
using System.Collections.Generic;
using System.Linq;
using LibraryMicroservices_docker.Models;

namespace LibraryMicroservices_docker.Services
{
    public class BookCatalogService
    {
        private List<Book> _books = new();

        public Book AddBook(string title, string author)
        {
            var book = new Book
            {
                Title = title,
                Author = author,
                IsAvailable = true
            };

            _books.Add(book);
            Console.WriteLine($"Книга добавлена: '{title}' - {author}");
            return book;
        }

        public Book GetBook(string id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public void UpdateAvailability(string bookId, bool available)
        {
            var book = GetBook(bookId);
            if (book != null)
            {
                book.IsAvailable = available;
            }
        }

        public List<Book> SearchBooks(string searchTerm)
        {
            return _books.Where(b =>
                b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}