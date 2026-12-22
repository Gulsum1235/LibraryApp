using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        public List<Loan> GetAll()
        {
            var list = new List<Loan>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT LoanId, BookId, MemberId, LoanDate, ReturnDate FROM Loans", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Loan
                        {
                            LoanId = (int)reader["LoanId"],
                            BookId = (int)reader["BookId"],
                            MemberId = (int)reader["MemberId"],
                            LoanDate = (DateTime)reader["LoanDate"],
                            ReturnDate = reader["ReturnDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ReturnDate"]
                        });
                    }
                }
            }
            return list;
        }

        public Loan GetById(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT LoanId, BookId, MemberId, LoanDate, ReturnDate FROM Loans WHERE LoanId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Loan
                        {
                            LoanId = (int)reader["LoanId"],
                            BookId = (int)reader["BookId"],
                            MemberId = (int)reader["MemberId"],
                            LoanDate = (DateTime)reader["LoanDate"],
                            ReturnDate = reader["ReturnDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ReturnDate"]
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Loan entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@BookId, @MemberId, @LoanDate, @ReturnDate)", conn);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Loans SET BookId = @BookId, MemberId = @MemberId, LoanDate = @LoanDate, ReturnDate = @ReturnDate WHERE LoanId = @Id", conn);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", entity.LoanId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Loans WHERE LoanId = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
