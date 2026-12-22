using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LoanManager
    {
        private readonly LoanRepository _loanRepo = new LoanRepository();
        private readonly BookRepository _bookRepo = new BookRepository();

        public List<Loan> GetAll() => _loanRepo.GetAll();

        public void Add(Loan loan)
        {
            var book = _bookRepo.GetById(loan.BookId);
            if (book == null || !book.IsAvailable)
                throw new Exception("Bu kitab hazırda mövcud deyil.");

            _loanRepo.Add(loan);
            book.IsAvailable = false;
            _bookRepo.Update(book);
        }

        public void ReturnBook(int loanId)
        {
            var loan = _loanRepo.GetById(loanId);
            if (loan == null || loan.ReturnDate != null) return;

            loan.ReturnDate = DateTime.Now;
            _loanRepo.Update(loan);

            var book = _bookRepo.GetById(loan.BookId);
            if (book != null)
            {
                book.IsAvailable = true;
                _bookRepo.Update(book);
            }
        }
    }
}
