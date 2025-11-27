using System;
using TumakovDZ10.Classes;
using TumakovBuildClasses;
using TumakovBankClasses;

namespace TumakovDZ10
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 11.1, Упражнение 11.2, Упражнение 12.1");
            int acc1 = AccountFactory.CreateAccount("Иван Иванов", 1000M);
            int acc2 = AccountFactory.CreateAccount("Пётр Петров");

            Console.WriteLine($"Счёт 1: {acc1}");
            Console.WriteLine($"Счёт 2: {acc2}");

            // Проверка баланса
            var account = AccountFactory.GetAccount(acc1);
            Console.WriteLine($"Баланс счёта {acc1}: {account.Balance}");

            // Закрытие счёта
            if (AccountFactory.CloseAccount(acc1))
                Console.WriteLine("Счёт 1 закрыт.");
            else
                Console.WriteLine("Счёт 1 не найден.");

            // Попытка получить закрытый счёт
            account = AccountFactory.GetAccount(acc1);
            if (account == null)
                Console.WriteLine("Счёт 1 больше не существует.");

            //Тестирование переопределённых методов
            var accA = AccountFactory.GetAccount(acc1);
            var accB = AccountFactory.GetAccount(acc2);

            Console.WriteLine($"accA == accB: {accA == accB}"); // true
            Console.WriteLine($"accA != accB: {accA != accB}"); // false 

            Console.WriteLine($"Информация о счёте: {accA}"); 



            Console.WriteLine("Домашнее задание 11.1, Домашнее задание 11.2");
            var b1 = Creator.CreateBuild(50.5, 16, 64, 2);
            var b2 = Creator.CreateBuild(10, 40, 1);
            var b3 = Creator.CreateBuild(5, 20);

            Console.WriteLine("Созданные здания:");
            Console.WriteLine(b1);
            Console.WriteLine();
            Console.WriteLine(b2);
            Console.WriteLine();
            Console.WriteLine(b3);
            Console.WriteLine();
            Creator.PrintAllBuildings();

            Console.WriteLine("Попытка удалить здание №10001...");
            bool removed = Creator.RemoveBuild(10001);
            Console.WriteLine(removed ? "Удалено успешно!" : "Здание не найдено.");

            Console.WriteLine("\nПосле удаления:");
            Creator.PrintAllBuildings();

            // Получение конкретного здания
            var building = Creator.GetBuild(10002);
            if (building != null)
            {
                Console.WriteLine("Найденное здание:");
                Console.WriteLine(building);
            }
            else
            {
                Console.WriteLine("Здание не найдено!");
            }

            Console.WriteLine("Упражнение 12.2");
            Rational r1 = new Rational(3, 4);      // 3/4
            Rational r2 = new Rational(2, 8);      // 1/4 
            Rational r3 = new Rational(-6, -8);   // 3/4
            Rational r4 = new Rational(5, 1);     // 5 

            Console.WriteLine($"r1 = {r1}");
            Console.WriteLine($"r2 = {r2}");
            Console.WriteLine($"r3 = {r3}");
            Console.WriteLine($"r4 = {r4}");

            Console.WriteLine($"r1 == r3: {r1 == r3}");

            Console.WriteLine($"r1 > r2: {r1 > r2}");
            Console.WriteLine($"r1 >= r3: {r1 >= r3}");
            Console.WriteLine($"r2 < r4: {r2 < r4}");

            Console.WriteLine($"r1 + r2 = {r1 + r2}");
            Console.WriteLine($"r1 - r2 = {r1 - r2}");
            Console.WriteLine($"r1 * r2 = {r1 * r2}");
            Console.WriteLine($"r4 / r1 = {r4 / r1}");

            Rational temp = r1;
            Console.WriteLine($"++r1 = {++temp}");
            temp = r1;
            Console.WriteLine("--r1 = {--temp}");

            float f = (float)r1;
            int i = (int)r4;
            Rational r5 = (Rational)7;

            Console.WriteLine($"float(r1) = {f}");
            Console.WriteLine($"int(r4) = {i}");
            Console.WriteLine($"Rational(7) = {r5}");

            Console.WriteLine("Домашнее задание 12.1");
            Complex a = new Complex(3, 4);
            Complex b = new Complex(1, -2);

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a == b: {a == b}");

            Console.WriteLine("Домашнее задание 12.1");
            Library library = new Library(3);
            library.AddBook(0, new Book("Война и мир", "Лев Толстой", "Эксмо"));
            library.AddBook(1, new Book("Преступление и наказание", "Фёдор Достоевский", "АСТ"));
            library.AddBook(2, new Book("Анна Каренина", "Лев Толстой", "Азбука"));
            Console.WriteLine("Книги до сортировки:");
            library.PrintBooks();

            Console.WriteLine("\nСортировка по названию:");
            library.SortBooks((book1, book2) => string.Compare(book1.Title, book2.Title));
            library.PrintBooks();

            Console.WriteLine("\nСортировка по автору:");
            library.SortBooks((book1, book2) => string.Compare(book1.Author, book2.Author));
            library.PrintBooks();

            Console.WriteLine("\nСортировка по издательству:");
            library.SortBooks((book1, book2) => string.Compare(book1.Publisher, book2.Publisher));
            library.PrintBooks();
        }
    }
}
