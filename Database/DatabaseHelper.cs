using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace FleetMS.Database
{
    public class DatabaseHelper
    {
        private static string dbPath = Path.Combine(
            Application.StartupPath, "FleetMS.db");

        public static string ConnectionString =>
            $"Data Source={dbPath}";

        public static void InitializeDatabase()
        {
            using (var con = new SqliteConnection(ConnectionString))
            {
                con.Open();
                CreateTables(con);
                SeedData(con);
            }
        }

        private static void CreateTables(SqliteConnection con)
        {
            string sql = @"
            CREATE TABLE IF NOT EXISTS Users (
                UserId    INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName  TEXT NOT NULL,
                Username  TEXT NOT NULL UNIQUE,
                Password  TEXT NOT NULL,
                Role      TEXT NOT NULL,
                IsActive  INTEGER DEFAULT 1
            );
            CREATE TABLE IF NOT EXISTS Vehicles (
                VehicleId      INTEGER PRIMARY KEY AUTOINCREMENT,
                RegistrationNo TEXT NOT NULL UNIQUE,
                Make           TEXT NOT NULL,
                Model          TEXT NOT NULL,
                Year           INTEGER,
                FuelType       TEXT,
                OdometerKm     REAL DEFAULT 0,
                Status         TEXT DEFAULT 'Active',
                DriverId       INTEGER
            );
            CREATE TABLE IF NOT EXISTS Trips (
                TripId        INTEGER PRIMARY KEY AUTOINCREMENT,
                VehicleId     INTEGER,
                DriverId      INTEGER,
                Origin        TEXT,
                Destination   TEXT,
                DistanceKm    REAL,
                StartDate     TEXT,
                EndDate       TEXT,
                Status        TEXT DEFAULT 'Scheduled'
            );
            CREATE TABLE IF NOT EXISTS FuelLogs (
                FuelLogId     INTEGER PRIMARY KEY AUTOINCREMENT,
                VehicleId     INTEGER,
                FuelDate      TEXT,
                Litres        REAL,
                PricePerLitre REAL,
                TotalCost     REAL,
                OdometerKm    REAL
            );
            CREATE TABLE IF NOT EXISTS MaintenanceLogs (
                MaintenanceId   INTEGER PRIMARY KEY AUTOINCREMENT,
                VehicleId       INTEGER,
                ServiceDate     TEXT,
                Description     TEXT,
                Cost            REAL,
                NextServiceKm   REAL
            );";

            var cmd = new SqliteCommand(sql, con);
            cmd.ExecuteNonQuery();
        }

        private static void SeedData(SqliteConnection con)
        {
            string check = "SELECT COUNT(*) FROM Users";
            var cmd = new SqliteCommand(check, con);
            long count = (long)cmd.ExecuteScalar();
            if (count > 0) return;

            string hashedPass = BCrypt.Net.BCrypt.HashPassword("Admin@123");
            string sql = $@"INSERT INTO Users 
                (FullName, Username, Password, Role)
                VALUES ('Admin User', 'admin', '{hashedPass}', 'Admin')";
            new SqliteCommand(sql, con).ExecuteNonQuery();
        }

        public static DataTable ExecuteQuery(string sql,
            SqliteParameter[] parameters = null)
        {
            using (var con = new SqliteConnection(ConnectionString))
            {
                con.Open();
                var cmd = new SqliteCommand(sql, con);
                if (parameters != null)
                    foreach (var p in parameters)
                        cmd.Parameters.Add(p);

                var dt = new DataTable();
                var reader = cmd.ExecuteReader();
                dt.Load(reader);
                return dt;
            }
        }

        public static int ExecuteNonQuery(string sql,
            SqliteParameter[] parameters = null)
        {
            using (var con = new SqliteConnection(ConnectionString))
            {
                con.Open();
                var cmd = new SqliteCommand(sql, con);
                if (parameters != null)
                    foreach (var p in parameters)
                        cmd.Parameters.Add(p);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}