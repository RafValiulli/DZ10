using System;

namespace TumakovDZ10.Classes
{
    public class Library
    {
        private Book[] books;
        public Library(int capacity)
        {
            books = new Book[capacity];
        }
        // Метод для добавления книги
        public void AddBook(int index, Book book)
        {
            if (index >= 0 && index < books.Length)
            {
                books[index] = book;
            }
            else
            {
                throw new IndexOutOfRangeException("Индекс выходит за пределы массива книг.");
            }
        }
        // Метод сортировки книг с использованием делегата
        public void SortBooks(BookComparer comparer)
        {
            if (books == null || books.Length <= 1)
                return;

            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - i - 1; j++)
                {
                    if (comparer(books[j], books[j + 1]) > 0)
                    {
                        // Обмен элементов
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }
        // Метод для вывода всех книг
        public void PrintBooks()
        {
            foreach (var book in books)
            {
                if (book != null)
                    Console.WriteLine(book);
            }
        }
    }
}
