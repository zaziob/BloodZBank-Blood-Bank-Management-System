using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace bloodZbank
{
    public class DATAACCES
    {


        private static readonly string connectionString = "Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(connectionString);

            // La mise en pool des connexions est activée par défaut dans ADO.NET.
            // Vous n'avez pas besoin d'ajouter de code spécifique pour activer la mise en pool.

            return connection;
        }
    }
}
    