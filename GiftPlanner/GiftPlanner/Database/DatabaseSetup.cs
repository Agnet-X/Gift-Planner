using System.Data.SqlClient;

namespace GiftPlanner.Database
{
    public static class DatabaseSetup
    {
        public static void Initialize()
        {
            CreateDatabaseIfNotExists();
            using (var conn = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                Exec(conn, @"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='People')
                    CREATE TABLE People (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Name NVARCHAR(100) NOT NULL,
                        Email NVARCHAR(100) NULL,
                        Preferences NVARCHAR(500) NULL,
                        Budget DECIMAL(10,2) NULL,
                        Notes NVARCHAR(500) NULL,
                        CreatedAt DATETIME NOT NULL DEFAULT GETDATE());");
                Exec(conn, @"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Gifts')
                    CREATE TABLE Gifts (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Name NVARCHAR(200) NOT NULL,
                        Category NVARCHAR(100) NOT NULL,
                        Price DECIMAL(10,2) NOT NULL,
                        Description NVARCHAR(500) NULL,
                        Link NVARCHAR(300) NULL,
                        CreatedAt DATETIME NOT NULL DEFAULT GETDATE());");
                Exec(conn, @"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Occasions')
                    CREATE TABLE Occasions (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        PersonId INT NOT NULL REFERENCES People(Id) ON DELETE CASCADE,
                        Title NVARCHAR(200) NOT NULL,
                        Type NVARCHAR(50) NOT NULL,
                        Date DATE NOT NULL,
                        Budget DECIMAL(10,2) NULL,
                        Notes NVARCHAR(500) NULL,
                        CreatedAt DATETIME NOT NULL DEFAULT GETDATE());");
                Exec(conn, @"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='OccasionGifts')
                    CREATE TABLE OccasionGifts (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        OccasionId INT NOT NULL REFERENCES Occasions(Id) ON DELETE CASCADE,
                        GiftId INT NOT NULL REFERENCES Gifts(Id),
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Planned',
                        Notes NVARCHAR(300) NULL,
                        AssignedAt DATETIME NOT NULL DEFAULT GETDATE());");
            }
        }

        private static void CreateDatabaseIfNotExists()
        {
            using (var conn = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;"))
            {
                conn.Open();
                Exec(conn, "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name='GiftPlannerDB') CREATE DATABASE GiftPlannerDB;");
            }
        }

        private static void Exec(SqlConnection c, string sql)
        {
            using (var cmd = new SqlCommand(sql, c)) cmd.ExecuteNonQuery();
        }
    }
}