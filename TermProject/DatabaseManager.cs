using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TermProject
{
    public class DatabaseManager
    {
        private readonly string _connectionString =
            @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TicketSystem.accdb;";

        private OleDbConnection GetConnection()
        {
            return new OleDbConnection(_connectionString);
        }

        private void AddParam(OleDbCommand cmd, string param, object value)
        {
            cmd.Parameters.AddWithValue(param, value ?? DBNull.Value);
        }

        public bool CreateUser(User user)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Users (FullName, Email, Username, Password)
                               VALUES (@FullName, @Email, @Username, @Password)";

                OleDbCommand cmd = new OleDbCommand(sql, conn);

                AddParam(cmd, "@FullName", user.Name);
                AddParam(cmd, "@Email", user.Email);
                AddParam(cmd, "@Password", user.Password);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public User GetUser(string username, string password)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string sql = @"SELECT * FROM Users 
                               WHERE Username = @Username AND Password = @Password";

                OleDbCommand cmd = new OleDbCommand(sql, conn);
                AddParam(cmd, "@Username", username);
                AddParam(cmd, "@Password", password);

                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            UserID = Convert.ToInt32(reader["UserID"]),
                            Name = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Password = reader["Password"].ToString()
                        };
                    }
                }
            }

            return null;
        }
        public User AuthenticateUser(string email, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE Email = ? AND Password = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                AddParam(cmd, "@Email", email);
                AddParam(cmd, "@Password", password);

                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new User
                    {
                        UserID = Convert.ToInt32(reader["UserID"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Password = reader["Password"].ToString(),
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                    };
                }
            }

            return null;
        }
        public bool InsertUser(User user)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO Users ([Name], [Email], [Password], [CreatedAt]) VALUES (?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                AddParam(cmd, "Name", user.Name);
                AddParam(cmd, "Email", user.Email);
                AddParam(cmd, "Password", user.Password);
                // DateTime
                OleDbParameter dateParam = new OleDbParameter();
                dateParam.OleDbType = OleDbType.Date;
                dateParam.Value = user.CreatedAt;
                cmd.Parameters.Add(dateParam);

                int rowsAffected = cmd.ExecuteNonQuery();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Event GetEventById(int id)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT [ID], [ArtistName], [Venue], [EventDate], [MaxCapacity], [TicketPrice], [ImagePath], [Description] 
                          FROM Events WHERE [ID] = ?"; OleDbCommand cmd = new OleDbCommand(sql, conn);
                AddParam(cmd, "ID", id);
                
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Event
                            {
                                EventID = Convert.ToInt32(reader["ID"]),
                                ArtistName = reader["ArtistName"].ToString(),
                                Venue = reader["Venue"].ToString(),
                                EventDate = Convert.ToDateTime(reader["EventDate"]),
                                MaxCapacity = Convert.ToInt32(reader["MaxCapacity"]),
                                TicketPrice = Convert.ToDouble(reader["TicketPrice"]),
                                ImagePath = reader["ImagePath"].ToString() ?? "",
                                Description = reader["Description"].ToString() ?? ""
                            };
                        }
                    }
                return null;
            }
        }

        public bool AddTicket(Ticket ticket)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Tickets ([UserID], [EventID], [Quantity], [PurchaseDate])
                               VALUES (?, ?, ?, ?)";

                OleDbCommand cmd = new OleDbCommand(sql, conn);

                AddParam(cmd, "UserID", ticket.UserID);
                AddParam(cmd, "EventID", ticket.EventID);
                AddParam(cmd, "Quantity", ticket.Quantity);

                OleDbParameter dateParam = new OleDbParameter();
                dateParam.OleDbType = OleDbType.Date;
                dateParam.Value = ticket.PurchaseDate;
                cmd.Parameters.Add(dateParam);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateTicket(Ticket ticket)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE Tickets
                               SET Quantity = @Quantity
                               WHERE TicketID = @TicketID";

                OleDbCommand cmd = new OleDbCommand(sql, conn);

                AddParam(cmd, "@Quantity", ticket.Quantity);
                AddParam(cmd, "@TicketID", ticket.TicketID);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteTicket(int ticketId)
        {
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string sql = @"DELETE FROM Tickets WHERE [TicketID] = ?";

                OleDbCommand cmd = new OleDbCommand(sql, conn);
                AddParam(cmd, "TicketID", ticketId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Ticket> GetTicketsByUser(int userId)
        {
            List<Ticket> tickets = new List<Ticket>();

            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();

                string sql = @"SELECT * FROM Tickets WHERE [UserID] = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                AddParam(cmd, "UserID", userId);

                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tickets.Add(new Ticket
                        {
                            TicketID = Convert.ToInt32(reader["TicketID"]),
                            UserID = Convert.ToInt32(reader["UserID"]),
                            EventID = Convert.ToInt32(reader["EventID"]),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            PurchaseDate = Convert.ToDateTime(reader["PurchaseDate"])
                        });
                    }
                }
            }

            return tickets;
        }

        public bool InsertRating(Rating rating)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO Ratings 
                          ([RatingEnjoyment], [UserID], [EventID], [RatingAtmosphere], [RatingSoundQuality], [WrittenReview], [RatingDate])
                          VALUES (?, ?, ?, ?, ?, ?, ?)";

                    using (var cmd = new OleDbCommand(sql, conn))
                    {
                        AddParam(cmd, "RatingEnjoyment", rating.RatingEnjoyment);
                        AddParam(cmd, "UserID", rating.UserID);
                        AddParam(cmd, "EventID", rating.EventID);
                        AddParam(cmd, "RatingAtmosphere", rating.RatingAtmosphere);
                        AddParam(cmd, "RatingSoundQuality", rating.RatingSoundQuality);
                        AddParam(cmd, "WrittenReview", rating.WrittenReview);

                        OleDbParameter dateParam = new OleDbParameter();
                        dateParam.OleDbType = OleDbType.Date;
                        dateParam.Value = rating.RatingDate;
                        cmd.Parameters.Add(dateParam);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting rating: {ex.Message}", "Database Error");
                return false;
            }
        }

        // get all events
        public List<Event> GetAllEvents()
        {
            List<Event> events = new List<Event>();
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT [ID], [ArtistName], [Venue], [EventDate], [MaxCapacity], [TicketPrice], [ImagePath], [Description] FROM Events";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        events.Add(new Event
                        {
                            EventID = Convert.ToInt32(reader["ID"]),
                            ArtistName = reader["ArtistName"].ToString(),
                            Venue = reader["Venue"].ToString(),
                            EventDate = Convert.ToDateTime(reader["EventDate"]),
                            TicketPrice = Convert.ToDouble(reader["TicketPrice"]),
                            ImagePath = reader["ImagePath"].ToString() ?? "",
                            Description = reader["Description"].ToString() ?? ""
                        });
                    }
                }
            }
            return events;
        }
        // get all reviews for an event
        public List<Rating> GetRatingsByEvent(int eventId)
        {
            List<Rating> ratings = new List<Rating>();
            using (OleDbConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Ratings WHERE [EventID] = ?";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                AddParam(cmd, "EventID", eventId);
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ratings.Add(new Rating
                        {
                            RatingID = Convert.ToInt32(reader["RatingID"]),
                            UserID = Convert.ToInt32(reader["UserID"]),
                            EventID = Convert.ToInt32(reader["EventID"]),
                            RatingEnjoyment = Convert.ToInt32(reader["RatingEnjoyment"]),
                            RatingAtmosphere = Convert.ToInt32(reader["RatingAtmosphere"]),
                            RatingSoundQuality = Convert.ToInt32(reader["RatingSoundQuality"]),
                            WrittenReview = reader["WrittenReview"].ToString(),
                            RatingDate = Convert.ToDateTime(reader["RatingDate"])
                        });
                    }
                }
            }
            return ratings;
        }
    }
}