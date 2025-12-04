using MySql.Data.MySqlClient;
using ExcursionsApp.Models;
using System.Collections.Generic;
using System;

namespace ExcursionsApp.Helpers
{
    public static class DatabaseHelper
    {
        private static string ConnStr = "Server=127.0.0.1;port=3306;Database=excursions_db;Uid=root;Pwd=root";

        public static User Authenticate(string login, string password)
        {
            var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand("SELECT * FROM users WHERE login = @login AND password = @password", conn);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);

            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32("id"),
                    Login = login,
                    FullName = reader.GetString("full_name"),
                    Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? null : reader.GetString("phone"),
                    Role = reader.GetString("role")
                };
            }
            return null;
        }

        public static void RegisterUser(string login, string password)
        {
            var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO users (login, password, full_name, role) " +
                "VALUES (@login, @password, @login, 'user')", conn);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.ExecuteNonQuery();
        }

        public static List<Excursion> GetExcursions()
        {
            var list = new List<Excursion>();
             var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(@"
                SELECT e.id, e.title, e.description, e.price, e.duration_hours,
                       e.guide_id, u.full_name AS guide_name, e.photo_path,
                       e.latitude, e.longitude
                FROM excursions e
                LEFT JOIN users u ON e.guide_id = u.id", conn);

             var reader = cmd.ExecuteReader();
            int idIdx = reader.GetOrdinal("id");
            int titleIdx = reader.GetOrdinal("title");
            int descIdx = reader.GetOrdinal("description");
            int priceIdx = reader.GetOrdinal("price");
            int hoursIdx = reader.GetOrdinal("duration_hours");
            int guideIdIdx = reader.GetOrdinal("guide_id");
            int guideNameIdx = reader.GetOrdinal("guide_name");
            int photoIdx = reader.GetOrdinal("photo_path");
            int latIdx = reader.GetOrdinal("latitude");
            int lngIdx = reader.GetOrdinal("longitude");

            while (reader.Read())
            {
                list.Add(new Excursion
                {
                    Id = reader.GetInt32(idIdx),
                    Title = reader.GetString(titleIdx),
                    Description = reader.GetString(descIdx),
                    Price = reader.GetDecimal(priceIdx),
                    DurationHours = reader.GetInt32(hoursIdx),
                    GuideId = reader.IsDBNull(guideIdIdx) ? (int?)null : reader.GetInt32(guideIdIdx),
                    GuideName = reader.IsDBNull(guideNameIdx) ? "Не назначен" : reader.GetString(guideNameIdx),
                    PhotoPath = reader.IsDBNull(photoIdx) ? null : reader.GetString(photoIdx),
                    Latitude = reader.IsDBNull(latIdx) ? (double?)null : reader.GetDouble(latIdx),
                    Longitude = reader.IsDBNull(lngIdx) ? (double?)null : reader.GetDouble(lngIdx)
                });
            }
            return list;
        }

        public static void AddExcursion(Excursion e)
        {
           var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(@"
                INSERT INTO excursions (title, description, price, duration_hours, guide_id, photo_path, latitude, longitude)
                VALUES (@title, @desc, @price, @hours, @guide, @photo, @lat, @lng)", conn);
            cmd.Parameters.AddWithValue("@title", e.Title);
            cmd.Parameters.AddWithValue("@desc", e.Description);
            cmd.Parameters.AddWithValue("@price", e.Price);
            cmd.Parameters.AddWithValue("@hours", e.DurationHours);
            cmd.Parameters.AddWithValue("@guide", e.GuideId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@photo", e.PhotoPath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@lat", e.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@lng", e.Longitude ?? (object)DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateExcursion(Excursion e)
        {
            var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(@"
                UPDATE excursions SET title=@title, description=@desc, price=@price,
                duration_hours=@hours, guide_id=@guide, photo_path=@photo, latitude=@lat, longitude=@lng
                WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", e.Id);
            cmd.Parameters.AddWithValue("@title", e.Title);
            cmd.Parameters.AddWithValue("@desc", e.Description);
            cmd.Parameters.AddWithValue("@price", e.Price);
            cmd.Parameters.AddWithValue("@hours", e.DurationHours);
            cmd.Parameters.AddWithValue("@guide", e.GuideId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@photo", e.PhotoPath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@lat", e.Latitude ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@lng", e.Longitude ?? (object)DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteExcursion(int id)
        {
             var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand("DELETE FROM excursions WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void BookExcursion(int userId, int excursionId)
        {
             var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand("INSERT INTO bookings (user_id, excursion_id) VALUES (@uid, @eid)", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@eid", excursionId);
            cmd.ExecuteNonQuery();
        }
    }
}