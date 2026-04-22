using Microsoft.Data.SqlClient;
using Flashcards.DataBase;
using Flashcards.UI;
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
            }
            MainMenu mainMenu = new MainMenu();
            mainMenu.WelcomeUser();
        }
    }
}