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
        private const String ConnectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketSystem.accdb;";

        private OleDbConnection GetConnection()
        {
            return new OleDbConnection(ConnectionString);
        }

        private void AddParam(OleDbCommand cmd, string name, object value)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        // user methods
        public bool InsertUser(User user)
        {
            const string sql =
                @"INSERT INTO Users (Name, Email, Password, CreatedAt)
                  VALUES (@Name, @Email, @Password, @CreatedAt)";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                AddParam(cmd, "@Name", user.Name);
                AddParam(cmd, "@Email", user.Email);
                AddParam(cmd, "@Password", user.Password);
                AddParam(cmd, "@CreatedAt", user.CreatedAt);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public User AuthenticateUser(string email, string password)
        {
            const string sql =
                @"SELECT * FROM Users 
                  WHERE Email = @Email AND Password = @Password";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                AddParam(cmd, "@Email", email);
                AddParam(cmd, "@Password", password);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User(
                            reader.GetInt32(reader.GetOrdinal("UserID")),
                            reader["Name"].ToString(),
                            reader["Email"].ToString(),
                            reader["Password"].ToString(),
                            Convert.ToDateTime(reader["CreatedAt"])
                        );
                    }
                }
            }
            return null;
        }

        // event methods

        public List<Event> GetAllEvents()
        {
            var list = new List<Event>();
            const string sql = @"SELECT * FROM Events ORDER BY EventDate ASC";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Event(
                            reader.GetInt32(reader.GetOrdinal("ID")),
                            reader["ArtistName"].ToString(),
                            reader["Venue"].ToString(),
                            Convert.ToDateTime(reader["EventDate"]),
                            Convert.ToInt32(reader["MaxCapacity"]),
                            Convert.ToDouble(reader["TicketPrice"]),
                            reader["ImagePath"].ToString(),
                            reader["Description"].ToString()
                        ));
                    }
                }
            }

            return list;
        }

        public Event GetEventById(int eventId)
        {
            const string sql =
                @"SELECT * FROM Events WHERE ID = @ID";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                AddParam(cmd, "@ID", eventId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Event(
                            reader.GetInt32(reader.GetOrdinal("ID")),
                            reader["ArtistName"].ToString(),
                            reader["Venue"].ToString(),
                            Convert.ToDateTime(reader["EventDate"]),
                            Convert.ToInt32(reader["MaxCapacity"]),
                            Convert.ToDouble(reader["TicketPrice"]),
                            reader["ImagePath"].ToString(),
                            reader["Description"].ToString()
                        );
                    }
                }
            }

            return null;
        }

        // rating methods

        public bool InsertRating(Rating rating)
        {
            const string sql =
                @"INSERT INTO Ratings 
                  (UserID, EventID, RatingAtmosphere, RatingSoundQuality, WrittenReview, RatingDate)
                  VALUES (@UserID, @EventID, @RatingAtmosphere, @RatingSoundQuality, @WrittenReview, @RatingDate)";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                AddParam(cmd, "@UserID", rating.UserID);
                AddParam(cmd, "@EventID", rating.EventID);
                AddParam(cmd, "@RatingAtmosphere", rating.RatingAtmosphere);
                AddParam(cmd, "@RatingSoundQuality", rating.RatingSoundQuality);
                AddParam(cmd, "@WrittenReview", rating.WrittenReview);
                AddParam(cmd, "@RatingDate", rating.RatingDate);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Rating> GetRatingsByEvent(int eventId)
        {
            var list = new List<Rating>();
            const string sql =
                @"SELECT * FROM Ratings 
                  WHERE EventID = @EventID
                  ORDER BY RatingDate DESC";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                AddParam(cmd, "@EventID", eventId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Rating(
                            reader.GetInt32(reader.GetOrdinal("RatingID")),
                            Convert.ToInt32(reader["UserID"]),
                            Convert.ToInt32(reader["EventID"]),
                            Convert.ToInt32(reader["RatingAtmosphere"]),
                            Convert.ToInt32(reader["RatingSoundQuality"]),
                            reader["WrittenReview"].ToString(),
                            Convert.ToDateTime(reader["RatingDate"])
                        ));
                    }
                }
            }

            return list;
        }

        // ticket methods

        public bool InsertTicket(Ticket ticket)
        {
            const string sql =
                @"INSERT INTO Tickets 
                  (UserID, EventID, Seat, Quantity, PurchaseDate)
                  VALUES (@UserID, @EventID, @Seat, @Quantity, @PurchaseDate)";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                AddParam(cmd, "@UserID", ticket.UserID);
                AddParam(cmd, "@EventID", ticket.EventID);
                AddParam(cmd, "@Seat", ticket.Seat);
                AddParam(cmd, "@Quantity", ticket.Quantity);
                AddParam(cmd, "@PurchaseDate", ticket.PurchaseDate);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Ticket> GetTicketsByUser(int userId)
        {
            var list = new List<Ticket>();
            const string sql =
                @"SELECT * FROM Tickets 
                  WHERE UserID = @UserID
                  ORDER BY PurchaseDate DESC";

            using (var conn = GetConnection())
            using (var cmd = new OleDbCommand(sql, conn))
            {
                AddParam(cmd, "@UserID", userId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Ticket(
                            reader.GetInt32(reader.GetOrdinal("TicketID")),
                            Convert.ToInt32(reader["UserID"]),
                            Convert.ToInt32(reader["EventID"]),
                            reader["Seat"].ToString(),
                            Convert.ToInt32(reader["Quantity"]),
                            Convert.ToDateTime(reader["PurchaseDate"])
                        ));
                    }
                }
            }

            return list;
        }
    }
}
