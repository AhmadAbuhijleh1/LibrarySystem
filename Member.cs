using System;

namespace LibrarySystem
{
    public abstract class Member
    {
        public int Id;
        public string Name;
        public string Phone;

        protected Book[] borrowedBooks;
        protected int borrowIndex;

        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;

            borrowedBooks = new Book[10];
            borrowIndex = 0;
        }

        public void BorrowBook(Book book)
        {
            if (borrowIndex < GetMaxBorrowLimit())
            {
                borrowedBooks[borrowIndex++] = book;
                book.IsBorrowed = true;
            }
            else
            {
                Console.WriteLine("Reached max borrow limit!");
            }
        }

        public void ReturnBook(Book book)
        {
            for (int i = 0; i < borrowIndex; i++)
            {
                if (borrowedBooks[i] == book)
                {
                    book.IsBorrowed = false;

                    borrowedBooks[i] = borrowedBooks[borrowIndex - 1];
                    borrowedBooks[borrowIndex - 1] = null;
                    borrowIndex--;
                    return;
                }
            }
        }

        public abstract int GetMaxBorrowLimit();

        public int GetBorrowedCount()
        {
            return borrowIndex;
        }

        public static bool operator >(Member m1, Member m2)
        {
            return m1.GetBorrowedCount() > m2.GetBorrowedCount();
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.GetBorrowedCount() < m2.GetBorrowedCount();
        }

        public static int operator +(Member m1, Member m2)
        {
            return m1.GetBorrowedCount() + m2.GetBorrowedCount();
        }
    }
}