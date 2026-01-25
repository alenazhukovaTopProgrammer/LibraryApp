using LibraryApp.Models;
using LibraryApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var library = new Library();
            bool running = true;
            while (running) 
            {
                Console.Clear();
                Console.WriteLine("=== Библиотека ===");
                Console.WriteLine("1. Добавить книгу");
                Console.WriteLine("2. Добавить журнал");
                Console.WriteLine("3. Показать все");
                Console.WriteLine("4. Поиск по автору");
                Console.WriteLine("5. Выдать книгу");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddBook(library); break;
                    case "2":
                        AddMagazine(library); break;
                    case "3":
                        ShowAll(library); break;
                    case "4":
                        SearchByAuthor(library); break;
                    case "5":
                        BorrowBook(library); break;
                    case "0":
                        running = false; break;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey(); break;
                }
            }
        }
        static void AddBook(Library library)
        {
            try
            {
                Console.Write("Книга: "); string title = Console.ReadLine();
                Console.Write("Автор: "); string author = Console.ReadLine();
                Console.Write("Год: "); int year = int.Parse(Console.ReadLine());
                Console.Write("Страницы: "); int pages = int.Parse(Console.ReadLine());
                library.AddItem(new Book(title, author, year, pages));
                Console.WriteLine("Книга добавлена!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }
        static void AddMagazine(Library library)
        {
            try
            {
                Console.Write("Название: "); string title = Console.ReadLine();
                Console.Write("Автор: "); string author = Console.ReadLine();
                Console.Write("Год: "); int year = int.Parse(Console.ReadLine());
                Console.Write("Выпуск: "); int issueNumber = int.Parse(Console.ReadLine());
                library.AddItem(new Magazine(title, author, year, issueNumber));
                Console.WriteLine("Журнал добавлен!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }
        static void ShowAll(Library library)
        {
            foreach (var item in library.GetAllItems())
                item.DisplayInfo();
            Console.ReadKey();
        }
        static void SearchByAuthor(Library library)
        {
            Console.Write("Автор: ");
            string author = Console.ReadLine();
            var books = library.GetBooksByAuthor(author);
            if (books != null)
                books.ForEach(b => Console.WriteLine(b));
            else
                Console.WriteLine("Книги не найдены.");
            Console.ReadKey();
        }
        static void BorrowBook(Library library)
        {
            try
            {
                Console.Write("Название книги: ");
                string title = Console.ReadLine();
                Book book = library.FindBookByTitle(title);
                if (book == null)
                {
                    Console.WriteLine("Книга не найдена");
                }
                else
                {
                    book.Borrow("Пользователь");
                    Console.WriteLine("Книга выдана");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }
    }
}
