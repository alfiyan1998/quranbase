using Quran_Kemenag_For_Windows;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Quran_Kemenag_for_Windows
{
    public class DatabaseService
    {
        private readonly string _dbPath;
        public DatabaseService()
        {
            string appFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string dataFolder = Path.Combine(appFolder, "QuranKemenagWindows");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);
            _dbPath = Path.Combine(dataFolder, "quran.kemenag");

            if (!File.Exists(_dbPath))
            {
                using (File.Create(_dbPath)) { }
                var conn = GetConnection();

                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Surah (
                    Id INTEGER PRIMARY KEY,
                    Nama TEXT NOT NULL,
                    JumlahAyat INTEGER NOT NULL
                )";
                cmd.ExecuteNonQuery();
            }
        }

        private SQLiteConnection GetConnection()
        {
            return new SQLiteConnection($"Data Source={_dbPath};Version=3;");
        }

        public List<Surah> GetSurahs()
        {
            var surat = new List<Surah>();
            var conn = GetConnection();
            conn.Open();
            var cmd = new SQLiteCommand("SELECT id, namalatin, namaarab, kategory, jumlahayat FROM namasurah ORDER BY Id", conn);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                surat.Add(new Surah
                {
                    SurahId = reader.GetInt32(0),
                    NamaLatin = reader.GetString(1),
                    NamaArab = reader.GetString(2),
                    Kategori = reader.GetString(3),
                    JumlahAyat = reader.GetInt32(4)
                });
            }
            return surat;
        }

        public List<(int Id, string Nama, string NamaArab, int JumlahAyat)> GetAllSurah()
        {
            var list = new List<(int, string, string, int)>();
            var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, namalatin, namaarab, jumlahayat FROM namasurah ORDER BY Id";
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3)));
            }
            return list;
        }

        // Return list of AyatModel instead of single string
        public List<AyatModel> GetAyat(int surahId, int ayatFrom, int ayatTo, string terjemahanBahasa = "id")
        {
            var results = new List<AyatModel>();
            var conn = GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT q.ayat, q.teks, s.NamaArab
                FROM quran q
                JOIN namasurah s ON q.surah = s.id
                WHERE q.surah = @surahId AND q.ayat >= @ayatId AND q.ayat <= @ayatTo";

            //parameter untuk mencegah sql injection
            cmd.Parameters.AddWithValue("@surahId", surahId);
            cmd.Parameters.AddWithValue("@ayatId", ayatFrom);
            cmd.Parameters.AddWithValue("@ayatTo", ayatTo);

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var teksAyat = SafeGetString(reader, "teks");
                    var teksLatin = SafeGetString(reader, "teks_latin");
                    var noAyat = SafeGetInt(reader, "ayat");

                    var model = new AyatModel
                    {
                        AyatNumber = noAyat,
                        Teks_Arab = teksAyat,
                        Teks_Latin = teksLatin,
                        Terjemahan = "Teks terjemahan"
                    };

                    // populate translation if available
                    try
                    {
                        var terjemahList = GetTerjemahan(terjemahanBahasa, surahId, noAyat, noAyat);
                        if (terjemahList != null && terjemahList.Count > 0)
                        {
                            model.Terjemahan = terjemahList[0].Teks ?? string.Empty;
                        }
                    }
                    catch
                    {
                        // ignore translation errors
                    }

                    results.Add(model);
                }
            }

            return results;
        }

        private static string SafeGetString(IDataRecord reader, string name)
        {
            try
            {
                var val = reader[name];
                return val == DBNull.Value ? string.Empty : val?.ToString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static int SafeGetInt(IDataRecord reader, string name)
        {
            try
            {
                var val = reader[name];
                if (val == DBNull.Value) return 0;
                if (val is long) return Convert.ToInt32((long)val);
                return Convert.ToInt32(val);
            }
            catch
            {
                return 0;
            }
        }

        //Ambil jumlah ayat untuk isi listbox jumlah ayat di task pane
        public int GetJumlahAyatBySurah(int surahId)
        {
            var conn = GetConnection();
            var cmd = conn.CreateCommand();
            {
                conn.Open();
                cmd.CommandText = "SELECT COUNT (*) FROM quran WHERE surah = @surahId";
                cmd.Parameters.AddWithValue("@surahId", surahId);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        // Ambil terjemahan per ayat dari database terjemahan berdasarkan bahasa, id surah dan id ayat.
        public List<(string Teks, string Footnote)> GetTerjemahan(string bahasa, int idSurah, int ayaFrom, int ayaTo)
        {
            //string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            string appFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string dataFolder = Path.Combine(appFolder, "QuranKemenagAddIns/terjemahan");

            var _dbPathTerjemah = Path.Combine(dataFolder, $"{bahasa}.ayt");

            var terjemah = new List<(string, string)>();
            var conn = new SQLiteConnection($"Data Source={_dbPathTerjemah};Version=3;");
            var cmd = conn.CreateCommand();
            conn.Open();

            cmd.CommandText = $@"
                SELECT text, text_fn FROM {bahasa}
                WHERE sura=@idSurah AND aya >= @ayaFrom AND aya <= @ayaTo";
            cmd.Parameters.AddWithValue("@idSurah", idSurah);
            cmd.Parameters.AddWithValue("@ayaFrom", ayaFrom);
            cmd.Parameters.AddWithValue("@ayaTo", ayaTo);

            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string teks = reader["text"]?.ToString() ?? "";
                string footnote = reader["text_fn"]?.ToString() ?? "";

                terjemah.Add((teks, footnote));
                //terjemah.Add(footnote);
            }
            return terjemah;
        }
        // versi awal
        public List<AyatResult> GetAyatSearch(string keyWord)
        {
            var results = new List<AyatResult>();
            var conn = GetConnection();
            var cmd = conn.CreateCommand();

            conn.Open();
            cmd.CommandText = @"
                SELECT q.surah, s.namalatin AS nama_surah, q.ayat, q.teks
                FROM quran q
                JOIN namasurah s ON q.surah = s.id
                WHERE q.gundul LIKE @keyWord";
            cmd.Parameters.AddWithValue("@keyWord", "%" + keyWord + "%");

            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var item = new AyatResult
                {
                    Surah = Convert.ToInt32(reader["surah"]),
                    SurahName = reader["nama_surah"]?.ToString(),
                    Ayat = Convert.ToInt32(reader["ayat"]),
                    Text = reader["teks"]?.ToString() ?? string.Empty
                };
                results.Add(item);
            }
            // Jika tidak ada hasil, tambahkan dummy item atau tampilkan pesan di UI
            if (results.Count == 0)
            {
                results.Add(new AyatResult
                {
                    Surah = 0,
                    SurahName = "(tidak ditemukan)",
                    Ayat = 0,
                    Text = "Tidak ada hasil untuk kata kunci: " + keyWord
                });
            }
            return results;
        }

        public List<AyatResult> GetAyatTranslationSearch(string bahasa, string keyWord)
        {
            var results = new List<AyatResult>();

            string appFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string dataFolder = Path.Combine(appFolder, "QuranKemenagAddIns/terjemahan");

            string _dbPathTerjemah = Path.Combine(dataFolder, $"{bahasa}.ayt");
            string _dbPathSurah = Path.Combine(dataFolder, "quran.kemenag"); // Pastikan path ini benar

            string pattern = Regex.IsMatch(keyWord, @"^\w+$") ? $@"\b{Regex.Escape(keyWord)}\b" : Regex.Escape(keyWord);
            SQLiteFunction.RegisterFunction(typeof(RegexFunction));

            using (var conn = new SQLiteConnection($"Data Source={_dbPathTerjemah};Version=3;"))
            {
                conn.Open();

                // Attach database quran.kemenag.db sebagai 'namasurah'
                using (var attachCmd = new SQLiteCommand($"ATTACH DATABASE '{_dbPath}' AS namasurah;", conn))
                {
                    attachCmd.ExecuteNonQuery();
                }

                string query = $@"
                        SELECT t.sura, s.namalatin AS nama_surah, t.aya, t.text
                        FROM {bahasa} t JOIN namasurah s ON t.sura = s.id
                        WHERE t.text REGEXP @pattern"; // ORDER BY t.sura, t.aya";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@pattern", pattern);

                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        var item = new AyatResult
                        {
                            Surah = Convert.ToInt32(reader["sura"]),
                            SurahName = reader["nama_surah"]?.ToString(),
                            Ayat = Convert.ToInt32(reader["aya"]),
                            Text = reader["text"]?.ToString() ?? string.Empty
                        };
                        results.Add(item);
                    }
                }
                // Optional: detach database
                using (var detachCmd = new SQLiteCommand("DETACH DATABASE namasurah;", conn))
                {
                    detachCmd.ExecuteNonQuery();
                }
            }

            // Jika tidak ada hasil
            if (results.Count == 0)
            {
                results.Add(new AyatResult
                {
                    Surah = 0,
                    SurahName = "(tidak ditemukan)",
                    Ayat = 0,
                    Text = "Tidak ada hasil untuk kata kunci: " + keyWord
                });
            }
            return results;
        }

        [SQLiteFunction(Name = "REGEXP", Arguments = 2, FuncType = FunctionType.Scalar)]
        public class RegexFunction : SQLiteFunction
        {
            public override object Invoke(object[] args)
            {
                if (args.Length != 2) return false;
                string? pattern = args[0]?.ToString();
                string? input = args[1]?.ToString();
                return Regex.IsMatch(input ?? "", pattern ?? "", RegexOptions.None);
            }
        }
        public void SaveSurahList(List<(int Id, string Nama, string NamaArab, int JumlahAyat)> surahList)
        {
            var conn = GetConnection();
            conn.Open();
            var tran = conn.BeginTransaction();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT OR REPLACE INTO Surah (id, nama, namaarab,jumlahayat) VALUES (@id, @nama, @namaarab,@jml)";
            foreach (var s in surahList)
            {
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", s.Id);
                cmd.Parameters.AddWithValue("@nama", s.Nama);
                cmd.Parameters.AddWithValue("@namaarab", s.NamaArab);
                cmd.Parameters.AddWithValue("@jml", s.JumlahAyat);
                cmd.ExecuteNonQuery();
            }
            tran.Commit();
        }
    }
}