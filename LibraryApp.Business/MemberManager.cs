using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class MemberManager
    {
        private readonly MemberRepository _memberRepo = new MemberRepository();

        public List<Member> GetAll() => _memberRepo.GetAll();

        public Member GetById(int id) => _memberRepo.GetById(id);

        public void Add(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FullName))
                throw new Exception("Üzvün adı boş ola bilməz.");
            _memberRepo.Add(member);
        }

        public void Update(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FullName))
                throw new Exception("Üzvün adı boş ola bilməz.");
            _memberRepo.Update(member);
        }

        public void Delete(int id) => _memberRepo.Delete(id);
    }
}
