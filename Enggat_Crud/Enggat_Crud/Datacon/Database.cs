using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enggat_Crud.Datacon
{
    public class Database
    {
        private static string connectionString =
            "Server=localhost;Database=librarydb;User ID=root;Password=1738;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
