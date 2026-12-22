using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class AuthorManager
    {
        private readonly AuthorRepository _authorRepo = new AuthorRepository();

        public List<Author> GetAll() => _authorRepo.GetAll();

        public Author GetById(int id) => _authorRepo.GetById(id);

        public void Add(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.FullName))
                throw new Exception("Müəllifin adı boş ola bilməz.");
            _authorRepo.Add(author);
        }

        public void Update(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.FullName))
                throw new Exception("Müəllifin adı boş ola bilməz.");
            _authorRepo.Update(author);
        }

        public void Delete(int id) => _authorRepo.Delete(id);
    }
}
