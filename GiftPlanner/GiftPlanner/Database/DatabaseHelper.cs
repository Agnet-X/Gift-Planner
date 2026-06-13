using System.Data.SqlClient;
using GiftPlanner.Models;

namespace GiftPlanner.Database
{
    public static class DatabaseHelper
    {
        public const string ConnectionString =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=GiftPlannerDB;Integrated Security=True;";

       
        public static List<Person> GetPeople(string search = "")
        {
            var list = new List<Person>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string sql = string.IsNullOrWhiteSpace(search)
                    ? "SELECT * FROM People ORDER BY Name"
                    : "SELECT * FROM People WHERE Name LIKE @s OR Email LIKE @s ORDER BY Name";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (!string.IsNullOrWhiteSpace(search)) cmd.Parameters.AddWithValue("@s", $"%{search}%");
                    using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(ReadPerson(r));
                }
            }
            return list;
        }

        public static Person? GetPerson(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM People WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader()) return r.Read() ? ReadPerson(r) : null;
                }
            }
        }

        public static void AddPerson(Person p)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO People(Name,Email,Preferences,Budget,Notes) VALUES(@n,@e,@p,@b,@no)", conn))
                {
                    cmd.Parameters.AddWithValue("@n",  p.Name);
                    cmd.Parameters.AddWithValue("@e",  (object?)p.Email       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p",  (object?)p.Preferences ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@b",  (object?)p.Budget      ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@no", (object?)p.Notes       ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdatePerson(Person p)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE People SET Name=@n,Email=@e,Preferences=@p,Budget=@b,Notes=@no WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@n",  p.Name);
                    cmd.Parameters.AddWithValue("@e",  (object?)p.Email       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p",  (object?)p.Preferences ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@b",  (object?)p.Budget      ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@no", (object?)p.Notes       ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeletePerson(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM People WHERE Id=@id", conn))
                { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
            }
        }

        private static Person ReadPerson(SqlDataReader r) => new Person
        {
            Id          = r.GetInt32(r.GetOrdinal("Id")),
            Name        = r.GetString(r.GetOrdinal("Name")),
            Email       = r.IsDBNull(r.GetOrdinal("Email"))       ? null : r.GetString(r.GetOrdinal("Email")),
            Preferences = r.IsDBNull(r.GetOrdinal("Preferences")) ? null : r.GetString(r.GetOrdinal("Preferences")),
            Budget      = r.IsDBNull(r.GetOrdinal("Budget"))      ? (decimal?)null : r.GetDecimal(r.GetOrdinal("Budget")),
            Notes       = r.IsDBNull(r.GetOrdinal("Notes"))       ? null : r.GetString(r.GetOrdinal("Notes")),
            CreatedAt   = r.GetDateTime(r.GetOrdinal("CreatedAt")),
        };
        public static List<Gift> GetGifts(string search = "", string category = "",
                                          decimal minPrice = 0, decimal maxPrice = decimal.MaxValue)
        {
            var list = new List<Gift>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"SELECT * FROM Gifts WHERE
                    Price>=@min AND Price<=@max
                    AND (@s='' OR Name LIKE @sl OR Description LIKE @sl)
                    AND (@c='' OR Category=@c) ORDER BY Name", conn))
                {
                    cmd.Parameters.AddWithValue("@min", minPrice);
                    cmd.Parameters.AddWithValue("@max", maxPrice == decimal.MaxValue ? 999999m : maxPrice);
                    cmd.Parameters.AddWithValue("@s",   search);
                    cmd.Parameters.AddWithValue("@sl",  $"%{search}%");
                    cmd.Parameters.AddWithValue("@c",   category);
                    using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(ReadGift(r));
                }
            }
            return list;
        }

        public static List<string> GetGiftCategories()
        {
            var list = new List<string>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT DISTINCT Category FROM Gifts ORDER BY Category", conn))
                using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(r.GetString(0));
            }
            return list;
        }

        public static void AddGift(Gift g)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO Gifts(Name,Category,Price,Description,Link) VALUES(@n,@c,@p,@d,@l)", conn))
                {
                    cmd.Parameters.AddWithValue("@n", g.Name);
                    cmd.Parameters.AddWithValue("@c", g.Category);
                    cmd.Parameters.AddWithValue("@p", g.Price);
                    cmd.Parameters.AddWithValue("@d", (object?)g.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@l", (object?)g.Link        ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateGift(Gift g)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Gifts SET Name=@n,Category=@c,Price=@p,Description=@d,Link=@l WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@n",  g.Name);
                    cmd.Parameters.AddWithValue("@c",  g.Category);
                    cmd.Parameters.AddWithValue("@p",  g.Price);
                    cmd.Parameters.AddWithValue("@d",  (object?)g.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@l",  (object?)g.Link        ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", g.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteGift(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Gifts WHERE Id=@id", conn))
                { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
            }
        }

        private static Gift ReadGift(SqlDataReader r) => new Gift
        {
            Id          = r.GetInt32(r.GetOrdinal("Id")),
            Name        = r.GetString(r.GetOrdinal("Name")),
            Category    = r.GetString(r.GetOrdinal("Category")),
            Price       = r.GetDecimal(r.GetOrdinal("Price")),
            Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
            Link        = r.IsDBNull(r.GetOrdinal("Link"))        ? null : r.GetString(r.GetOrdinal("Link")),
            CreatedAt   = r.GetDateTime(r.GetOrdinal("CreatedAt")),
        };
        public static List<Occasion> GetOccasions(int personId = 0, string type = "")
        {
            var list = new List<Occasion>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"SELECT o.*,p.Name AS PersonName FROM Occasions o
                    INNER JOIN People p ON o.PersonId=p.Id
                    WHERE (@pid=0 OR o.PersonId=@pid) AND (@t='' OR o.Type=@t) ORDER BY o.Date", conn))
                {
                    cmd.Parameters.AddWithValue("@pid", personId);
                    cmd.Parameters.AddWithValue("@t",   type);
                    using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(ReadOccasion(r));
                }
            }
            return list;
        }

        public static Occasion? GetOccasion(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"SELECT o.*,p.Name AS PersonName FROM Occasions o
                    INNER JOIN People p ON o.PersonId=p.Id WHERE o.Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader()) return r.Read() ? ReadOccasion(r) : null;
                }
            }
        }

        public static void AddOccasion(Occasion o)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO Occasions(PersonId,Title,Type,Date,Budget,Notes) VALUES(@pid,@t,@tp,@d,@b,@n)", conn))
                {
                    cmd.Parameters.AddWithValue("@pid", o.PersonId);
                    cmd.Parameters.AddWithValue("@t",   o.Title);
                    cmd.Parameters.AddWithValue("@tp",  o.Type);
                    cmd.Parameters.AddWithValue("@d",   o.Date.Date);
                    cmd.Parameters.AddWithValue("@b",   (object?)o.Budget ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@n",   (object?)o.Notes  ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateOccasion(Occasion o)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE Occasions SET PersonId=@pid,Title=@t,Type=@tp,Date=@d,Budget=@b,Notes=@n WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@pid", o.PersonId);
                    cmd.Parameters.AddWithValue("@t",   o.Title);
                    cmd.Parameters.AddWithValue("@tp",  o.Type);
                    cmd.Parameters.AddWithValue("@d",   o.Date.Date);
                    cmd.Parameters.AddWithValue("@b",   (object?)o.Budget ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@n",   (object?)o.Notes  ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id",  o.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteOccasion(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM Occasions WHERE Id=@id", conn))
                { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
            }
        }

        private static Occasion ReadOccasion(SqlDataReader r) => new Occasion
        {
            Id         = r.GetInt32(r.GetOrdinal("Id")),
            PersonId   = r.GetInt32(r.GetOrdinal("PersonId")),
            PersonName = r.GetString(r.GetOrdinal("PersonName")),
            Title      = r.GetString(r.GetOrdinal("Title")),
            Type       = r.GetString(r.GetOrdinal("Type")),
            Date       = r.GetDateTime(r.GetOrdinal("Date")),
            Budget     = r.IsDBNull(r.GetOrdinal("Budget")) ? (decimal?)null : r.GetDecimal(r.GetOrdinal("Budget")),
            Notes      = r.IsDBNull(r.GetOrdinal("Notes"))  ? null : r.GetString(r.GetOrdinal("Notes")),
            CreatedAt  = r.GetDateTime(r.GetOrdinal("CreatedAt")),
        };

       
        public static List<OccasionGift> GetOccasionGifts(int occasionId)
        {
            var list = new List<OccasionGift>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"SELECT og.*,g.Name AS GiftName,g.Category AS GiftCategory,g.Price AS GiftPrice
                    FROM OccasionGifts og INNER JOIN Gifts g ON og.GiftId=g.Id
                    WHERE og.OccasionId=@oid ORDER BY og.AssignedAt", conn))
                {
                    cmd.Parameters.AddWithValue("@oid", occasionId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new OccasionGift
                            {
                                Id           = r.GetInt32(r.GetOrdinal("Id")),
                                OccasionId   = r.GetInt32(r.GetOrdinal("OccasionId")),
                                GiftId       = r.GetInt32(r.GetOrdinal("GiftId")),
                                GiftName     = r.GetString(r.GetOrdinal("GiftName")),
                                GiftCategory = r.GetString(r.GetOrdinal("GiftCategory")),
                                GiftPrice    = r.GetDecimal(r.GetOrdinal("GiftPrice")),
                                Status       = r.GetString(r.GetOrdinal("Status")),
                                Notes        = r.IsDBNull(r.GetOrdinal("Notes")) ? null : r.GetString(r.GetOrdinal("Notes")),
                                AssignedAt   = r.GetDateTime(r.GetOrdinal("AssignedAt")),
                            });
                }
            }
            return list;
        }

        public static void AddOccasionGift(int occasionId, int giftId, string status, string? notes)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("INSERT INTO OccasionGifts(OccasionId,GiftId,Status,Notes) VALUES(@oid,@gid,@s,@n)", conn))
                {
                    cmd.Parameters.AddWithValue("@oid", occasionId);
                    cmd.Parameters.AddWithValue("@gid", giftId);
                    cmd.Parameters.AddWithValue("@s",   status);
                    cmd.Parameters.AddWithValue("@n",   (object?)notes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateOccasionGiftStatus(int id, string status)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("UPDATE OccasionGifts SET Status=@s WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@s",   status);
                    cmd.Parameters.AddWithValue("@id",  id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteOccasionGift(int id)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE FROM OccasionGifts WHERE Id=@id", conn))
                { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
            }
        }

        public static (int people, int gifts, int occasions, int assignments) GetDashboardStats()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"SELECT
                    (SELECT COUNT(*) FROM People),
                    (SELECT COUNT(*) FROM Gifts),
                    (SELECT COUNT(*) FROM Occasions),
                    (SELECT COUNT(*) FROM OccasionGifts)", conn))
                using (var r = cmd.ExecuteReader())
                {
                    r.Read();
                    return (r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3));
                }
            }
        }

        public static List<Occasion> GetUpcomingOccasions(int days = 30)
        {
            var list = new List<Occasion>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"SELECT o.*,p.Name AS PersonName FROM Occasions o
                    INNER JOIN People p ON o.PersonId=p.Id
                    WHERE o.Date BETWEEN CAST(GETDATE() AS DATE) AND CAST(DATEADD(DAY,@d,GETDATE()) AS DATE)
                    ORDER BY o.Date", conn))
                {
                    cmd.Parameters.AddWithValue("@d", days);
                    using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(ReadOccasion(r));
                }
            }
            return list;
        }

        public static List<Gift> GetSuggestedGifts(decimal budget, string category = "")
        {
            var list = new List<Gift>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM Gifts WHERE Price<=@b AND (@c='' OR Category=@c) ORDER BY Price DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@b", budget);
                    cmd.Parameters.AddWithValue("@c", category);
                    using (var r = cmd.ExecuteReader()) while (r.Read()) list.Add(ReadGift(r));
                }
            }
            return list;
        }
    }
}
