using System;
using System.Linq;
using LibraryMicroservices_docker.Services;
using LibraryMicroservices_docker.Models;

namespace LibraryMicroservices_docker
{
    public class LibraryApp
    {
        private readonly BookCatalogService _catalog;
        private readonly UserProfileService _users;
        private readonly BookLendingService _lending;

        public LibraryApp()
        {
            _catalog = new BookCatalogService();
            _users = new UserProfileService();
            _lending = new BookLendingService(_catalog, _users);
        }

        public void Run()
        {
            Console.WriteLine("СИСТЕМА УПРАВЛЕНИЯ БИБЛИОТЕКОЙ (Микросервисы)");
            Console.WriteLine("=============================================\n");

            // Сначала демонстрация
            Demo();

            // Затем интерактивное меню
            ShowInteractiveMenu();
        }

        private void Demo()
        {
            Console.WriteLine("--- ДЕМОНСТРАЦИЯ РАБОТЫ СИСТЕМЫ ---\n");

            try
            {
                // 1. Добавление книг
                var book1 = _catalog.AddBook("Война и мир", "Лев Толстой");
                var book2 = _catalog.AddBook("Преступление и наказание", "Федор Достоевский");
                var book3 = _catalog.AddBook("1984", "Джордж Оруэлл");

                // 2. Регистрация пользователей
                var user1 = _users.RegisterUser("Иван Петров");
                var user2 = _users.RegisterUser("Мария Сидорова");

                Console.WriteLine("\n--- ТЕСТИРОВАНИЕ СИСТЕМЫ ---\n");

                // 3. Выдача книг
                _lending.BorrowBook(book1.Id, user1.Id);
                _lending.BorrowBook(book2.Id, user2.Id);

                // 4. Попытка выдать уже занятую книгу
                try
                {
                    _lending.BorrowBook(book1.Id, user2.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }

                // 5. Возврат книги
                _lending.ReturnBook(book1.Id, user1.Id);

                Console.WriteLine("\n--- ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА ---\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при демонстрации: " + ex.Message);
            }
        }

        private void ShowInteractiveMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Показать все книги");
                Console.WriteLine("2. Показать всех пользователей");
                Console.WriteLine("3. Показать активные займы");
                Console.WriteLine("4. Добавить книгу в библиотеку");
                Console.WriteLine("5. Зарегистрировать пользователя");
                Console.WriteLine("6. Выдать книгу");
                Console.WriteLine("7. Вернуть книгу");
                Console.WriteLine("8. Поиск книг");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAllBooks();
                        break;
                    case "2":
                        ShowAllUsers();
                        break;
                    case "3":
                        ShowActiveLoans();
                        break;
                    case "4":
                        AddBookInteractive();
                        break;
                    case "5":
                        RegisterUserInteractive();
                        break;
                    case "6":
                        BorrowBookInteractive();
                        break;
                    case "7":
                        ReturnBookInteractive();
                        break;
                    case "8":
                        SearchBooksInteractive();
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        private void ShowAllBooks()
        {
            var books = _catalog.GetAllBooks();
            Console.WriteLine("СПИСОК КНИГ:");
            Console.WriteLine("------------");

            if (books.Any())
            {
                for (int i = 0; i < books.Count; i++)
                {
                    var book = books[i];
                    Console.WriteLine($"{i + 1}. {book.Title} - {book.Author} [{(book.IsAvailable ? "Доступна" : "Выдана")}]");
                }
            }
            else
            {
                Console.WriteLine("В библиотеке нет книг.");
            }
        }

        private void ShowAllUsers()
        {
            var users = _users.GetAllUsers();
            Console.WriteLine("СПИСОК ПОЛЬЗОВАТЕЛЕЙ:");
            Console.WriteLine("---------------------");

            if (users.Any())
            {
                for (int i = 0; i < users.Count; i++)
                {
                    var user = users[i];
                    Console.WriteLine($"{i + 1}. {user.Name}");
                }
            }
            else
            {
                Console.WriteLine("Нет зарегистрированных пользователей.");
            }
        }

        private void ShowActiveLoans()
        {
            var activeLoans = _lending.GetActiveLoans();
            Console.WriteLine("АКТИВНЫЕ ЗАЙМЫ:");
            Console.WriteLine("---------------");

            if (activeLoans.Any())
            {
                for (int i = 0; i < activeLoans.Count; i++)
                {
                    var loan = activeLoans[i];
                    var book = _catalog.GetBook(loan.BookId);
                    var user = _users.GetUser(loan.UserId);
                    Console.WriteLine($"{i + 1}. {book.Title} -> {user.Name} (с {loan.LoanDate:dd.MM.yyyy})");
                }
            }
            else
            {
                Console.WriteLine("Нет активных займов.");
            }
        }

        private void AddBookInteractive()
        {
            Console.Write("Введите название книги: ");
            var title = Console.ReadLine();

            Console.Write("Введите автора книги: ");
            var author = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Ошибка: название и автор не могут быть пустыми.");
                return;
            }

            try
            {
                var book = _catalog.AddBook(title, author);
                Console.WriteLine("Книга успешно добавлена!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при добавлении книги: " + ex.Message);
            }
        }

        private void RegisterUserInteractive()
        {
            Console.Write("Введите имя пользователя: ");
            var name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ошибка: имя не может быть пустым.");
                return;
            }

            try
            {
                var user = _users.RegisterUser(name);
                Console.WriteLine("Пользователь успешно зарегистрирован!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при регистрации пользователя: " + ex.Message);
            }
        }

        private void BorrowBookInteractive()
        {
            var books = _catalog.GetAllBooks().Where(b => b.IsAvailable).ToList();
            var users = _users.GetAllUsers();

            if (!books.Any())
            {
                Console.WriteLine("Нет доступных книг для выдачи.");
                return;
            }

            if (!users.Any())
            {
                Console.WriteLine("Нет зарегистрированных пользователей.");
                return;
            }

            Console.WriteLine("ВЫБОР КНИГИ ДЛЯ ВЫДАЧИ:");
            Console.WriteLine("----------------------");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i].Title} - {books[i].Author}");
            }

            Console.Write("\nВыберите номер книги: ");
            if (!int.TryParse(Console.ReadLine(), out int bookIndex) || bookIndex < 1 || bookIndex > books.Count)
            {
                Console.WriteLine("Неверный номер книги.");
                return;
            }

            Console.WriteLine("\nВЫБОР ПОЛЬЗОВАТЕЛЯ:");
            Console.WriteLine("------------------");
            for (int i = 0; i < users.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {users[i].Name}");
            }

            Console.Write("\nВыберите номер пользователя: ");
            if (!int.TryParse(Console.ReadLine(), out int userIndex) || userIndex < 1 || userIndex > users.Count)
            {
                Console.WriteLine("Неверный номер пользователя.");
                return;
            }

            var selectedBook = books[bookIndex - 1];
            var selectedUser = users[userIndex - 1];

            try
            {
                var loan = _lending.BorrowBook(selectedBook.Id, selectedUser.Id);
                Console.WriteLine("Книга успешно выдана!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при выдаче книги: " + ex.Message);
            }
        }

        private void ReturnBookInteractive()
        {
            var activeLoans = _lending.GetActiveLoans();

            if (!activeLoans.Any())
            {
                Console.WriteLine("Нет активных займов для возврата.");
                return;
            }

            Console.WriteLine("ВЫБОР ЗАЙМА ДЛЯ ВОЗВРАТА:");
            Console.WriteLine("------------------------");
            for (int i = 0; i < activeLoans.Count; i++)
            {
                var loan = activeLoans[i];
                var book = _catalog.GetBook(loan.BookId);
                var user = _users.GetUser(loan.UserId);
                Console.WriteLine($"{i + 1}. {book.Title} -> {user.Name} (с {loan.LoanDate:dd.MM.yyyy})");
            }

            Console.Write("\nВыберите номер займа для возврата: ");
            if (!int.TryParse(Console.ReadLine(), out int loanIndex) || loanIndex < 1 || loanIndex > activeLoans.Count)
            {
                Console.WriteLine("Неверный номер займа.");
                return;
            }

            var selectedLoan = activeLoans[loanIndex - 1];

            try
            {
                var returnedLoan = _lending.ReturnBook(selectedLoan.BookId, selectedLoan.UserId);
                Console.WriteLine("Книга успешно возвращена!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при возврате книги: " + ex.Message);
            }
        }

        private void SearchBooksInteractive()
        {
            Console.Write("Введите поисковый запрос (название или автор): ");
            var searchTerm = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Console.WriteLine("Ошибка: поисковый запрос не может быть пустым.");
                return;
            }

            var results = _catalog.SearchBooks(searchTerm);
            Console.WriteLine($"РЕЗУЛЬТАТЫ ПОИСКА '{searchTerm}':");
            Console.WriteLine("--------------------------------");

            if (results.Any())
            {
                for (int i = 0; i < results.Count; i++)
                {
                    var book = results[i];
                    Console.WriteLine($"{i + 1}. {book.Title} - {book.Author} [{(book.IsAvailable ? "Доступна" : "Выдана")}]");
                }
                Console.WriteLine($"\nНайдено книг: {results.Count}");
            }
            else
            {
                Console.WriteLine("Книги по вашему запросу не найдены.");
            }
        }
    }
}