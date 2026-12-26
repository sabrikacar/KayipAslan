using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace KayipAslan
{
    internal static class Db
    {
        // Veritabanının uygulamanın çalıştığı klasörde bulunmasını sağlar.
        private static readonly string DbYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "aslan.db");

        private static string BaglantiMetni =>
            "Data Source=" + DbYolu + ";Version=3;";

        // Veritabanına bağlanır.
        private static SQLiteConnection Baglan()
        {
            var c = new SQLiteConnection(BaglantiMetni);
            c.Open();
            return c;
        }

        // SQL komutunu ve parametrelerini hazırlar.
        private static SQLiteCommand Komut(
            SQLiteConnection c, string sql, object[] p)
        {
            var k = new SQLiteCommand(sql, c);

            if (p != null)
            {
                for (int i = 0; i < p.Length; i++)
                {
                    k.Parameters.AddWithValue(
                        "@" + i,
                        p[i] ?? DBNull.Value
                    );
                }
            }

            return k;
        }

        // INSERT, UPDATE, DELETE ve CREATE gibi komutları çalıştırır.
        public static void Calistir(string sql, params object[] p)
        {
            using (var c = Baglan())
            using (var k = Komut(c, sql, p))
            {
                k.ExecuteNonQuery();
            }
        }

        // Tek bir değer döndüren SQL sorgularını çalıştırır.
        public static object TekDeger(string sql, params object[] p)
        {
            using (var c = Baglan())
            using (var k = Komut(c, sql, p))
            {
                return k.ExecuteScalar();
            }
        }

        // Birden fazla satır döndüren sorguları DataTable'a aktarır.
        public static DataTable Tablo(string sql, params object[] p)
        {
            var t = new DataTable();

            using (var c = Baglan())
            using (var k = Komut(c, sql, p))
            using (var r = k.ExecuteReader())
            {
                t.Load(r);
            }

            return t;
        }

        // Şifreyi SHA256 ile özetler.
        public static string Hash(string s)
        {
            using (var sha = SHA256.Create())
            {
                byte[] b = sha.ComputeHash(
                    Encoding.UTF8.GetBytes(s)
                );

                return BitConverter.ToString(b).Replace("-", "");
            }
        }

        // Gerekli tabloları oluşturur.
        public static void Hazirla()
        {
            Calistir(
                "CREATE TABLE IF NOT EXISTS Users (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "Ad TEXT UNIQUE, " +
                "Sifre TEXT)"
            );

            Calistir(
                "CREATE TABLE IF NOT EXISTS Scores (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "UserId INTEGER, " +
                "Level INTEGER, " +
                "Points INTEGER, " +
                "Tarih TEXT)"
            );
        }
    }
}
