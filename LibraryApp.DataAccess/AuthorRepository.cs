using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        public List<Author> GetAll()
        {
            var list = new List<Author>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT AuthorId, FullName, Country FROM Authors", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Author
                        {
                            AuthorId = (int)reader["AuthorId"],
                            FullName = reader["FullName"].ToString(),
                            Country = reader["Country"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Author GetById(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT AuthorId, FullName, Country FROM Authors WHERE AuthorId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Author
                        {
                            AuthorId = (int)reader["AuthorId"],
                            FullName = reader["FullName"].ToString(),
                            Country = reader["Country"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Author entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Authors (FullName, Country) VALUES (@FullName, @Country)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Country", (object)entity.Country ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Author entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Authors SET FullName = @FullName, Country = @Country WHERE AuthorId = @Id", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Country", (object)entity.Country ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", entity.AuthorId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Authors WHERE AuthorId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
