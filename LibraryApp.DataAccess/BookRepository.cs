using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT BookId, Title, AuthorId, PublishYear, IsAvailable FROM Books", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Book
                        {
                            BookId = (int)reader["BookId"],
                            Title = reader["Title"].ToString(),
                            AuthorId = (int)reader["AuthorId"],
                            PublishYear = (int)reader["PublishYear"],
                            IsAvailable = (bool)reader["IsAvailable"]
                        });
                    }
                }
            }
            return list;
        }

        public Book GetById(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT BookId, Title, AuthorId, PublishYear, IsAvailable FROM Books WHERE BookId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Book
                        {
                            BookId = (int)reader["BookId"],
                            Title = reader["Title"].ToString(),
                            AuthorId = (int)reader["AuthorId"],
                            PublishYear = (int)reader["PublishYear"],
                            IsAvailable = (bool)reader["IsAvailable"]
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Book entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Books (Title, AuthorId, PublishYear, IsAvailable) VALUES (@Title, @AuthorId, @PublishYear, @IsAvailable)", conn);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@PublishYear", entity.PublishYear);
                cmd.Parameters.AddWithValue("@IsAvailable", entity.IsAvailable);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Books SET Title = @Title, AuthorId = @AuthorId, PublishYear = @PublishYear, IsAvailable = @IsAvailable WHERE BookId = @Id", conn);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@PublishYear", entity.PublishYear);
                cmd.Parameters.AddWithValue("@IsAvailable", entity.IsAvailable);
                cmd.Parameters.AddWithValue("@Id", entity.BookId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Books WHERE BookId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
