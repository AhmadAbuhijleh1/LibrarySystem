using System;

namespace LibrarySystem
{
    public class Library
    {
        private Book[] books;
        private Member[] members;
        private Transaction[] transactions;

        private int bookIndex;
        private int memberIndex;
        private int transactionIndex;

        public static int TotalBorrowedBooks = 0;

        private IFineCalculator fineCalculator;

        public Library(int bSize, int mSize, int tSize)
        {
            books = new Book[bSize];
            members = new Member[mSize];
            transactions = new Transaction[tSize];

            fineCalculator = new SimpleFineCalculator();
        }

        public void AddBook(Book book)
        {
            books[bookIndex++] = book;
        }

        public void AddMember(Member member)
        {
            members[memberIndex++] = member;
        }

        private Book FindBook(int id)
        {
            foreach (var b in books)
                if (b != null && b.Id == id)
                    return b;
            return null;
        }

        private Member FindMember(int id)
        {
            foreach (var m in members)
                if (m != null && m.Id == id)
                    return m;
            return null;
        }

        public void BorrowBook(int memberId, int bookId)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m != null && b != null && !b.IsBorrowed)
            {
                m.BorrowBook(b);

                transactions[transactionIndex++] =
                    new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Borrow);

                TotalBorrowedBooks++;
            }
            else
            {
                Console.WriteLine("Borrow failed!");
            }
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m != null && b != null)
            {
                m.ReturnBook(b);

                double fine = fineCalculator.CalculateFine(daysLate);
                Console.WriteLine($"Fine = {fine}");

                transactions[transactionIndex++] =
                    new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Return);

                TotalBorrowedBooks--;
            }
        }

        public void PrintTransactions()
        {
            foreach (var t in transactions)
            {
                if (t != null)
                    t.Display();
            }
        }
    }
}