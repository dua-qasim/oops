using Microsoft.Data.SqlClient;

namespace PerfumeSystem;

public static class Db
{
    public static string Server = @".\SQLEXPRESS";

    public static string ConnStr = "Server=" + Server + ";Database=PerfumeDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static void Setup()
    {
        string masterConn = "Server=" + Server + ";Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

        using (SqlConnection con = new SqlConnection(masterConn))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("IF DB_ID('PerfumeDB') IS NULL CREATE DATABASE PerfumeDB", con);
            cmd.ExecuteNonQuery();
        }

        string sql = @"
IF OBJECT_ID('Perfumes', 'U') IS NULL
    CREATE TABLE Perfumes (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Price INT NOT NULL,
        Quantity INT NOT NULL);

IF OBJECT_ID('Customers', 'U') IS NULL
    CREATE TABLE Customers (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(11) NOT NULL UNIQUE);

IF OBJECT_ID('Sales', 'U') IS NULL
    CREATE TABLE Sales (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        PerfumeName NVARCHAR(100) NOT NULL,
        Quantity INT NOT NULL,
        Bill INT NOT NULL);

IF OBJECT_ID('Admins', 'U') IS NULL
    CREATE TABLE Admins (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(50) NOT NULL);

IF NOT EXISTS (SELECT 1 FROM Perfumes)
BEGIN
    INSERT INTO Perfumes (Name, Price, Quantity) VALUES ('Prime edenrobe', 4000, 30);
    INSERT INTO Perfumes (Name, Price, Quantity) VALUES ('Dior Suavage', 20000, 50);
    INSERT INTO Perfumes (Name, Price, Quantity) VALUES ('Alpha Men', 4500, 10);
    INSERT INTO Perfumes (Name, Price, Quantity) VALUES ('Janan by J.', 7500, 35);
END

IF NOT EXISTS (SELECT 1 FROM Admins)
    INSERT INTO Admins (Username, Password) VALUES ('admin', '1234');";

        using (SqlConnection con = new SqlConnection(ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();
        }
    }
}
