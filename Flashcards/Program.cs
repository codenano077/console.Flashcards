using Microsoft.Data.SqlClient;
using Flashcards.DataBase;
namespace Flashcards
{
    class Program
    {
        static void Main(string[] args)
        {
            var db = new Database();

            using (var connection = db.GetConnection())
            {
                connection.Open();
                Console.WriteLine("Database connection successful!");
                Console.ReadLine();
            }
        }
    }
}