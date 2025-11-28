using System;
using System.Collections.Generic;
using System.Linq;
using LibraryMicroservices_docker.Models;

namespace LibraryMicroservices_docker.Services
{
    public class BookLendingService
    {
        private List<BookLoan> _loans = new();
        private readonly BookCatalogService _catalog;
        private readonly UserProfileService _users;

        public BookLendingService(BookCatalogService catalog, UserProfileService users)
        {
            _catalog = catalog;
            _users = users;
        }

        public BookLoan BorrowBook(string bookId, string userId)
        {
            // Проверка существования пользователя
            if (!_users.UserExists(userId))
            {
                throw new Exception("Пользователь не найден");
            }

            // Проверка книги
            var book = _catalog.GetBook(bookId);
            if (book == null)
                throw new Exception("Книга не найдена");

            if (!book.IsAvailable)
                throw new Exception("Книга уже выдана");

            // Создание займа
            var loan = new BookLoan
            {
                BookId = bookId,
                UserId = userId
            };

            _loans.Add(loan);

            // Обновление статуса книги
            _catalog.UpdateAvailability(bookId, false);

            var user = _users.GetUser(userId);
            Console.WriteLine($"Книга выдана: '{book.Title}' пользователю {user.Name}");
            return loan;
        }

        public BookLoan ReturnBook(string bookId, string userId)
        {
            var loan = _loans.FirstOrDefault(l =>
                l.BookId == bookId &&
                l.UserId == userId &&
                l.ReturnDate == null);

            if (loan == null)
                throw new Exception("Активный займ не найден");

            loan.ReturnDate = DateTime.Now;
            _catalog.UpdateAvailability(bookId, true);

            var book = _catalog.GetBook(bookId);
            var user = _users.GetUser(userId);
            Console.WriteLine($"Книга возвращена: '{book.Title}' от {user.Name}");

            return loan;
        }

        public List<BookLoan> GetActiveLoans()
        {
            return _loans.Where(l => l.ReturnDate == null).ToList();
        }

        public List<BookLoan> GetUserLoans(string userId)
        {
            return _loans.Where(l => l.UserId == userId).ToList();
        }
    }
}