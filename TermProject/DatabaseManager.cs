using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TermProject
{
    public class DatabaseManager
    {
        private static readonly string ConnString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketSystem.accdb;";

        // Validate login
        public User ValidateUser(string email, string password)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnString))
            {
                conn.Open();

                string sql = "SELECT UserId, FullName, Email, Password FROM Users " +
                             "WHERE Email = @email AND Password = @pass";

                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@pass", password);

                using (OleDbDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new User(
                            rdr.GetInt32(0),
                            rdr.GetString(1),
                            rdr.GetString(2),
                            rdr.GetString(3)
                        );
                    }
                }
            }
            return null;
        }
        // create user
        public bool CreateUser(User newUser)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnString))
            {
                conn.Open();
                // Check if email already exists
                string checkSql = "SELECT COUNT(*) FROM Users WHERE Email = @e";
                OleDbCommand checkCmd = new OleDbCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@e", newUser.Email);
                int count = (int)checkCmd.ExecuteScalar();
               
                if (count > 0)
                {
                    return false; // Email already registered
                }
                // Insert new user
                string insertSql = "INSERT INTO Users (FullName, Email, Password) " +
                                   "VALUES (@n, @e, @p)";
                OleDbCommand insertCmd = new OleDbCommand(insertSql, conn);
                insertCmd.Parameters.AddWithValue("@n", newUser.FullName);
                insertCmd.Parameters.AddWithValue("@e", newUser.Email);
                insertCmd.Parameters.AddWithValue("@p", newUser.Password);
                insertCmd.ExecuteNonQuery();
                return true;
            }
        }
        // Update user profile
        public static void UpdateUser(User u)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnString))
            {
                conn.Open();
                string sql = "UPDATE Users SET FullName=@n WHERE UserId=@id";

                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@n", u.FullName);
                cmd.Parameters.AddWithValue("@id", u.UserId);
                cmd.ExecuteNonQuery();
            }
        }

        // Load purchase history
        public static DataTable GetUserPurchases(int userId)
        {
            using (OleDbConnection conn = new OleDbConnection(ConnString))
            {
                conn.Open();
                string sql =
                    "SELECT EventTitle, Quantity, TotalPrice, PurchaseDate " +
                    "FROM Purchases WHERE UserId=@u";

                OleDbDataAdapter da = new OleDbDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@u", userId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}

