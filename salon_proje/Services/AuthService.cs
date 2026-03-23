using MeetingApp.Data;
using MeetingApp.Models;
using System.Data.SQLite;

namespace MeetingApp.Services
{
    public static class AuthService
    {
        // TC + Email + Şifre ile giriş
        public static User Login(string tc, string email, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            string sql = "SELECT * FROM Users WHERE TC=@tc AND Email=@email";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@tc", tc);
            cmd.Parameters.AddWithValue("@email", email);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            string hash = reader["PasswordHash"].ToString();
            if (!BCrypt.Net.BCrypt.Verify(password, hash)) return null;

            var user = new User
            {
                Id = Convert.ToInt32(reader["Id"]),
                FullName = reader["FullName"].ToString(),
                Username = reader["Username"].ToString(),
                Email = reader["Email"].ToString(),
                TC = reader["TC"].ToString(),
                IsAdmin = Convert.ToBoolean(reader["IsAdmin"]),
                IsApproved = Convert.ToBoolean(reader["IsApproved"]),
                IsEarlyLeaver = Convert.ToBoolean(reader["IsEarlyLeaver"])
            };

            // Sadece admin tanımladığı onaylı kullanıcılar girebilir
            if (!user.IsApproved) return null;

            return user;
        }

        // Admin panelinden kullanıcı oluşturma
        public static bool CreateUser(User user, string plainPassword)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                string hash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
                string sql = @"
                    INSERT INTO Users 
                    (FullName, Username, Email, TC, PasswordHash, IsAdmin, IsApproved)
                    VALUES 
                    (@fn, @un, @em, @tc, @ph, 0, 1)";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@fn", user.FullName);
                cmd.Parameters.AddWithValue("@un", user.Username);
                cmd.Parameters.AddWithValue("@em", user.Email);
                cmd.Parameters.AddWithValue("@tc", user.TC);
                cmd.Parameters.AddWithValue("@ph", hash);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch { return false; }
        }

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var conn = DatabaseHelper.GetConnection();
            string sql = "SELECT * FROM Users WHERE IsAdmin = 0";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    FullName = reader["FullName"].ToString(),
                    Username = reader["Username"].ToString(),
                    Email = reader["Email"].ToString(),
                    TC = reader["TC"].ToString(),
                    IsApproved = Convert.ToBoolean(reader["IsApproved"]),
                    IsEarlyLeaver = Convert.ToBoolean(reader["IsEarlyLeaver"]),
                    CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString())
                });
            }
            return list;
        }

        public static void DeleteUser(int userId)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new SQLiteCommand(
                "DELETE FROM Users WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }
    }
}