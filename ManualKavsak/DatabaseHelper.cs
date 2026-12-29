using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace ManualKavsak
{
    public class DatabaseHelper
    {
        private string dbFileName;
        public string connectionString;

        public DatabaseHelper(string databaseFileName)
        {
            dbFileName = databaseFileName;
            connectionString = "Data Source=" + dbFileName;
            CreateDatabase();
        }

        private void CreateDatabase()
        {
            try
            {
                if (!File.Exists(dbFileName))
                {
                    SQLiteConnection.CreateFile(dbFileName);
                }
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string usersQuery = "CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT NOT NULL UNIQUE, Password TEXT NOT NULL)";
                    using (SQLiteCommand cmd = new SQLiteCommand(usersQuery, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    string scoresQuery = "CREATE TABLE IF NOT EXISTS Scores (Id INTEGER PRIMARY KEY AUTOINCREMENT, UserId INTEGER NOT NULL, Level INTEGER NOT NULL, Score INTEGER NOT NULL, CarsPassed INTEGER NOT NULL, DatePlayed TEXT NOT NULL)";
                    using (SQLiteCommand cmd = new SQLiteCommand(scoresQuery, connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    connection.Close();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Veritabanı oluşturulurken hata meydana geldi: " + exc.Message);
            }
        }

        public bool RegisterUser(string username, string password)
        {
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    using (SQLiteCommand kontrol = new SQLiteCommand("SELECT Id FROM Users WHERE Username = @username", con))
                    {
                        kontrol.Parameters.AddWithValue("@username", username);
                        using (SQLiteDataReader reader = kontrol.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Close();
                                con.Close();
                                return false;
                            }
                            reader.Close();
                        }
                    }
                    using (SQLiteCommand komut = new SQLiteCommand("INSERT INTO Users (Username, Password) VALUES (@username, @password)", con))
                    {
                        komut.Parameters.AddWithValue("@username", username);
                        komut.Parameters.AddWithValue("@password", password);
                        komut.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Kullanıcı kaydedilirken hata meydana geldi: " + exc.Message);
                return false;
            }
            return true;
        }

        public int LoginUser(string username, string password)
        {
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    using (SQLiteCommand komut = new SQLiteCommand("SELECT Id FROM Users WHERE Username = @username AND Password = @password", con))
                    {
                        komut.Parameters.AddWithValue("@username", username);
                        komut.Parameters.AddWithValue("@password", password);
                        using (SQLiteDataReader reader = komut.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Read();
                                int id = reader.GetInt32(0);
                                reader.Close();
                                con.Close();
                                return id;
                            }
                            reader.Close();
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Giriş yapılırken hata meydana geldi: " + exc.Message);
            }
            return 0;
        }

        public string SaveScore(int userId, int level, int score, int carsPassed)
        {
            string datePlayed = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    using (SQLiteCommand komut = new SQLiteCommand("INSERT INTO Scores (UserId, Level, Score, CarsPassed, DatePlayed) VALUES (@userId, @level, @score, @carsPassed, @datePlayed)", con))
                    {
                        komut.Parameters.AddWithValue("@userId", userId);
                        komut.Parameters.AddWithValue("@level", level);
                        komut.Parameters.AddWithValue("@score", score);
                        komut.Parameters.AddWithValue("@carsPassed", carsPassed);
                        komut.Parameters.AddWithValue("@datePlayed", datePlayed);
                        komut.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Puan kaydedilirken hata meydana geldi: " + exc.Message);
            }
            return datePlayed;
        }

        public DataTable GetScores(int userId)
        {
            DataTable tablo = new DataTable();
            tablo.Columns.Add("Tarih");
            tablo.Columns.Add("Seviye");
            tablo.Columns.Add("Puan");
            tablo.Columns.Add("Geçen Araç");
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    using (SQLiteCommand komut = new SQLiteCommand("SELECT DatePlayed, Level, Score, CarsPassed FROM Scores WHERE UserId = @userId ORDER BY Id", con))
                    {
                        komut.Parameters.AddWithValue("@userId", userId);
                        using (SQLiteDataReader reader = komut.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tablo.Rows.Add(reader["DatePlayed"].ToString(), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3));
                            }
                            reader.Close();
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Verileri çekerken hata meydana geldi: " + exc.Message);
            }
            return tablo;
        }
    }
}
