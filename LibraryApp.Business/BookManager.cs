using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class BookManager
    {
        private readonly BookRepository _bookRepo = new BookRepository();

        public List<Book> GetAll() => _bookRepo.GetAll();

        public Book GetById(int id) => _bookRepo.GetById(id);

        public void Add(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new Exception("Kitabın adı boş ola bilməz.");
            if (book.AuthorId <= 0)
                throw new Exception("Müəllif seçilməlidir.");
            _bookRepo.Add(book);
        }

        public void Update(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new Exception("Kitabın adı boş ola bilməz.");
            _bookRepo.Update(book);
        }

        public void Delete(int id) => _bookRepo.Delete(id);
    }
}
