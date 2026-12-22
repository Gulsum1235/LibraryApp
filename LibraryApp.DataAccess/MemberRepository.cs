using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        public List<Member> GetAll()
        {
            var list = new List<Member>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT MemberId, FullName, Email, Phone FROM Members", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Member
                        {
                            MemberId = (int)reader["MemberId"],
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Phone = reader["Phone"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public Member GetById(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT MemberId, FullName, Email, Phone FROM Members WHERE MemberId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Member
                        {
                            MemberId = (int)reader["MemberId"],
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Phone = reader["Phone"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Member entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Members (FullName, Email, Phone) VALUES (@FullName, @Email, @Phone)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", (object)entity.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object)entity.Phone ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Member entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Members SET FullName = @FullName, Email = @Email, Phone = @Phone WHERE MemberId = @Id", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", (object)entity.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object)entity.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", entity.MemberId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Members WHERE MemberId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
