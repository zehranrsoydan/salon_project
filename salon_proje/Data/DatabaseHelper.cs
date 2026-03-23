using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using MeetingApp.Models;

namespace MeetingApp.Data
{
    public static class DatabaseHelper
    {
        private static string dbPath = Path.Combine(
            Application.StartupPath, "meetingapp.db");

        public static string ConnectionString =>
            $"Data Source={dbPath};Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
                SQLiteConnection.CreateFile(dbPath);

            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Username TEXT NOT NULL UNIQUE,
                    Email TEXT NOT NULL UNIQUE,
                    TC TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    IsAdmin INTEGER DEFAULT 0,
                    IsApproved INTEGER DEFAULT 0,
                    IsEarlyLeaver INTEGER DEFAULT 0,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                );

                CREATE TABLE IF NOT EXISTS Salons (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    Capacity INTEGER DEFAULT 0,
                    IsActive INTEGER DEFAULT 1
                );

                CREATE TABLE IF NOT EXISTS Meetings (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    SalonId INTEGER NOT NULL,
                    MeetingDate TEXT NOT NULL,
                    EndTime TEXT NOT NULL,
                    QrToken TEXT NOT NULL UNIQUE,
                    IsActive INTEGER DEFAULT 1,
                    FOREIGN KEY (SalonId) REFERENCES Salons(Id)
                );

                CREATE TABLE IF NOT EXISTS MeetingApplications (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MeetingId INTEGER NOT NULL,
                    UserId INTEGER NOT NULL,
                    Status INTEGER DEFAULT 0,
                    AppliedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                    CheckInTime TEXT,
                    CheckOutTime TEXT,
                    IsLateRejected INTEGER DEFAULT 0,
                    IsEarlyLeaver INTEGER DEFAULT 0,
                    FOREIGN KEY (MeetingId) REFERENCES Meetings(Id),
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                );
            ";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();

            CreateDefaultAdmin(conn);
        }

        private static void CreateDefaultAdmin(SQLiteConnection conn)
        {
            string check = "SELECT COUNT(*) FROM Users WHERE IsAdmin = 1";
            using var checkCmd = new SQLiteCommand(check, conn);
            long count = (long)checkCmd.ExecuteScalar();

            if (count == 0)
            {
                string hash = BCrypt.Net.BCrypt.HashPassword("Admin123");
                string insert = @"
                    INSERT INTO Users 
                    (FullName, Username, Email, TC, PasswordHash, IsAdmin, IsApproved)
                    VALUES 
                    ('Sistem Admini', 'admin', 'admin@sistem.com', 
                     '00000000000', @hash, 1, 1)";
                using var cmd = new SQLiteCommand(insert, conn);
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.ExecuteNonQuery();
            }
        }

        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        // ──────────────────────────────────────────
        // SALON İŞLEMLERİ
        // ──────────────────────────────────────────

        public static List<Salon> GetAllSalons()
        {
            var list = new List<Salon>();
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand(
                "SELECT * FROM Salons WHERE IsActive = 1", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Salon
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    Capacity = Convert.ToInt32(reader["Capacity"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public static void AddSalon(Salon salon)
        {
            using var conn = GetConnection();
            string sql = @"INSERT INTO Salons (Name, Description, Capacity, IsActive)
                           VALUES (@name, @desc, @cap, 1)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", salon.Name);
            cmd.Parameters.AddWithValue("@desc", salon.Description ?? "");
            cmd.Parameters.AddWithValue("@cap", salon.Capacity);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateSalon(Salon salon)
        {
            using var conn = GetConnection();
            string sql = @"UPDATE Salons 
                           SET Name=@name, Description=@desc, Capacity=@cap 
                           WHERE Id=@id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", salon.Name);
            cmd.Parameters.AddWithValue("@desc", salon.Description ?? "");
            cmd.Parameters.AddWithValue("@cap", salon.Capacity);
            cmd.Parameters.AddWithValue("@id", salon.Id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteSalon(int salonId)
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand(
                "UPDATE Salons SET IsActive=0 WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", salonId);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────────────────────
        // TOPLANTI İŞLEMLERİ
        // ──────────────────────────────────────────

        public static List<Meeting> GetAllMeetings()
        {
            var list = new List<Meeting>();
            using var conn = GetConnection();
            string sql = @"
                SELECT m.*, s.Name as SalonName 
                FROM Meetings m
                JOIN Salons s ON m.SalonId = s.Id
                WHERE m.IsActive = 1
                ORDER BY m.MeetingDate DESC";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Meeting
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Title = reader["Title"].ToString(),
                    SalonId = Convert.ToInt32(reader["SalonId"]),
                    SalonName = reader["SalonName"].ToString(),
                    MeetingDate = DateTime.Parse(reader["MeetingDate"].ToString()),
                    EndTime = DateTime.Parse(reader["EndTime"].ToString()),
                    QrToken = reader["QrToken"].ToString(),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                });
            }
            return list;
        }

        public static void AddMeeting(Meeting meeting)
        {
            using var conn = GetConnection();
            string sql = @"
                INSERT INTO Meetings (Title, SalonId, MeetingDate, EndTime, QrToken, IsActive)
                VALUES (@title, @salonId, @date, @end, @token, 1)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@title", meeting.Title);
            cmd.Parameters.AddWithValue("@salonId", meeting.SalonId);
            cmd.Parameters.AddWithValue("@date", meeting.MeetingDate.ToString("s"));
            cmd.Parameters.AddWithValue("@end", meeting.EndTime.ToString("s"));
            cmd.Parameters.AddWithValue("@token", meeting.QrToken);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteMeeting(int meetingId)
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand(
                "UPDATE Meetings SET IsActive=0 WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", meetingId);
            cmd.ExecuteNonQuery();
        }

        // ──────────────────────────────────────────
        // BAŞVURU İŞLEMLERİ
        // ──────────────────────────────────────────

        public static List<MeetingApplication> GetApplicationsByMeeting(int meetingId)
        {
            var list = new List<MeetingApplication>();
            using var conn = GetConnection();
            string sql = @"
                SELECT ma.*, u.FullName as UserFullName, u.Email as UserEmail,
                       m.Title as MeetingTitle
                FROM MeetingApplications ma
                JOIN Users u ON ma.UserId = u.Id
                JOIN Meetings m ON ma.MeetingId = m.Id
                WHERE ma.MeetingId = @mid";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@mid", meetingId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MeetingApplication
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    MeetingId = Convert.ToInt32(reader["MeetingId"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserFullName = reader["UserFullName"].ToString(),
                    UserEmail = reader["UserEmail"].ToString(),
                    MeetingTitle = reader["MeetingTitle"].ToString(),
                    Status = (ApplicationStatus)Convert.ToInt32(reader["Status"]),
                    AppliedAt = DateTime.Parse(reader["AppliedAt"].ToString()),
                    CheckInTime = reader["CheckInTime"] == DBNull.Value ? null :
                        DateTime.Parse(reader["CheckInTime"].ToString()),
                    CheckOutTime = reader["CheckOutTime"] == DBNull.Value ? null :
                        DateTime.Parse(reader["CheckOutTime"].ToString()),
                    IsLateRejected = Convert.ToBoolean(reader["IsLateRejected"]),
                    IsEarlyLeaver = Convert.ToBoolean(reader["IsEarlyLeaver"])
                });
            }
            return list;
        }

        public static List<MeetingApplication> GetAllApplications()
        {
            var list = new List<MeetingApplication>();
            using var conn = GetConnection();
            string sql = @"
                SELECT ma.*, u.FullName as UserFullName, u.Email as UserEmail,
                       m.Title as MeetingTitle
                FROM MeetingApplications ma
                JOIN Users u ON ma.UserId = u.Id
                JOIN Meetings m ON ma.MeetingId = m.Id
                ORDER BY ma.AppliedAt DESC";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new MeetingApplication
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    MeetingId = Convert.ToInt32(reader["MeetingId"]),
                    UserId = Convert.ToInt32(reader["UserId"]),
                    UserFullName = reader["UserFullName"].ToString(),
                    UserEmail = reader["UserEmail"].ToString(),
                    MeetingTitle = reader["MeetingTitle"].ToString(),
                    Status = (ApplicationStatus)Convert.ToInt32(reader["Status"]),
                    AppliedAt = DateTime.Parse(reader["AppliedAt"].ToString())
                });
            }
            return list;
        }

        public static bool HasUserApplied(int meetingId, int userId)
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM MeetingApplications WHERE MeetingId=@mid AND UserId=@uid",
                conn);
            cmd.Parameters.AddWithValue("@mid", meetingId);
            cmd.Parameters.AddWithValue("@uid", userId);
            return (long)cmd.ExecuteScalar() > 0;
        }

        public static bool IsUserEarlyLeaver(int userId)
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand(
                "SELECT IsEarlyLeaver FROM Users WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", userId);
            var result = cmd.ExecuteScalar();
            return Convert.ToBoolean(result);
        }

        public static void AddApplication(int meetingId, int userId)
        {
            using var conn = GetConnection();
            string sql = @"
                INSERT INTO MeetingApplications (MeetingId, UserId, Status, AppliedAt)
                VALUES (@mid, @uid, 0, @date)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@mid", meetingId);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("s"));
            cmd.ExecuteNonQuery();
        }

        public static void UpdateApplicationStatus(int appId, ApplicationStatus status)
        {
            using var conn = GetConnection();
            using var cmd = new SQLiteCommand(
                "UPDATE MeetingApplications SET Status=@s WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@s", (int)status);
            cmd.Parameters.AddWithValue("@id", appId);
            cmd.ExecuteNonQuery();
        }
    }
}