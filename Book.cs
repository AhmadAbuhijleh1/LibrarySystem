using System;

namespace LibrarySystem
{
    public class Book
    {
        public int Id;
        public string Title;
        public string Author;
        public double Price;
        public bool IsBorrowed;

        public Book(int id, string title, string author, double price)
        {
            Id = id;
            Title = title;
            Author = author;
            Price = price;
            IsBorrowed = false;
        }

        public void Display()
        {
            Console.WriteLine($"ID: {Id}, Title: {Title}, Author: {Author}, Price: {Price}, Borrowed: {IsBorrowed}");
        }
    }
}