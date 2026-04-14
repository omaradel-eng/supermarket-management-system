using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp11
{
    internal class Db
    {

        public static SQLiteConnection GetConnection()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WinFormsApp11"
            );

            Directory.CreateDirectory(folder);

            string dbPath = Path.Combine(folder, "store.db");

            var con = new SQLiteConnection($"Data Source={dbPath};Version=3;");
            con.Open();
            return con;
        }
    }
}
