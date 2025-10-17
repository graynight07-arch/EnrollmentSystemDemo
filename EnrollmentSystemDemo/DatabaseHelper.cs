using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace EnrollmentSystemDemo
{
    public static class DatabaseHelper
    {
        //private static string dbPath = Path.Combine(Application.StartupPath, "enrollment.db");
        //private static string connectionString = $"Data Source={Path.Combine(Application.StartupPath, "enrollment.db")};Version=3;";

        private static string DbFile => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "enrollment.db");
        private static string connectionString => $"Data Source={DbFile};Version=3;";
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        
        public static void InitializeDatabase()
        {
            bool exists = File.Exists(DbFile);
            if (!exists)
            {
                SQLiteConnection.CreateFile(DbFile);
            }

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string createUsers = @"
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL
);
";
                string createStudents = @"
CREATE TABLE IF NOT EXISTS Students (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentNumber TEXT,
    FullName TEXT,
    Course TEXT
);
";
                using (var cmd = new SQLiteCommand(createUsers, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SQLiteCommand(createStudents, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username = @u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", "admin");
                    long count = (long)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        using (var ins = new SQLiteCommand("INSERT INTO Users (Username, Password) VALUES (@u,@p)", conn))
                        {
                            ins.Parameters.AddWithValue("@u", "admin");
                            ins.Parameters.AddWithValue("@p", "admin123"); 
                            ins.ExecuteNonQuery();
                        }
                    }
                }
            }
        }


        public static DataTable GetStudents()
        {
            DataTable dt = new DataTable();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var da = new SQLiteDataAdapter("SELECT * FROM Students", conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static void AddStudent(string studentNumber, string fullName, string course)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("INSERT INTO Students (StudentNumber, FullName, Course) VALUES (@sn,@fn,@c)", conn))
                {
                    cmd.Parameters.AddWithValue("@sn", studentNumber);
                    cmd.Parameters.AddWithValue("@fn", fullName);
                    cmd.Parameters.AddWithValue("@c", course);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateStudent(int id, string studentNumber, string fullName, string course)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("UPDATE Students SET StudentNumber=@sn, FullName=@fn, Course=@c WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@sn", studentNumber);
                    cmd.Parameters.AddWithValue("@fn", fullName);
                    cmd.Parameters.AddWithValue("@c", course);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteStudent(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("DELETE FROM Students WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool ValidateUser(string username, string password)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
