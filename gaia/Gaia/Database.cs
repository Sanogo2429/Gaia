using System;
using MySql.Data.MySqlClient; // ✔️ Correctement écrit

namespace Gaia
{
    internal class Database
    {
        private string connectionString = "server=localhost;user=root;database=SerreDB;port=3306;password=TON_MOT_DE_PASSE";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
