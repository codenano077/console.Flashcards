using Microsoft.Data.SqlClient;

namespace Flashcards.DataBase
{
    class Database
    {
        private string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FlashcardsDB;Trusted_Connection=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}