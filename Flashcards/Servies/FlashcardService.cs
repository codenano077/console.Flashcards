using Microsoft.Data.SqlClient;
using Flashcards.DataBase;
namespace Flashcards.Services
{
    class FlashcardService
    {
        private readonly Database _db = new Database();

        public void AddFlashCard(string front, string back, int StackId)
        {

            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = @"INSERT INTO Flashcard (Front, Back , StackId) VALUES (@Front, @Back, @StackId)";

                using( var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Front", front);
                    command.Parameters.AddWithValue("@Back", back);
                    command.Parameters.AddWithValue("@StackId", StackId);

                    command.ExecuteNonQuery();
                }
            }

            Console.WriteLine("Flashcard added successfully!");
        }

        public void ViewFlashCards(int stackId)
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = @"SELECT * FROM FlashCard WHERE StackId = @stackId";

                using (var command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@StackId",stackId);

                    using(var reader = command.ExecuteReader())
                    {
                        if(!reader.HasRows)
                        {
                            Console.WriteLine("No Flashcards found");
                            return;
                        }

                        while(reader.Read())
                        {
                            Console.WriteLine($"ID: {reader["ID"]}");
                            Console.WriteLine($"Q: {reader["Front"]}");
                            Console.WriteLine($"A: {reader["Back"]}");
                            Console.WriteLine("----------------------");
                        }
                    }
                }
            }
        }

        public void DeleteFlashCard(int flashCardId)
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = @"DELETE FROM FlashCard WHERE Id = @flashCardId";

                using(var command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@flashCardId", flashCardId);

                    int rows = command.ExecuteNonQuery();

                    if(rows > 0)
                    {
                        Console.WriteLine("Flashcard deleted sucessfully!");
                    }
                    else
                    {
                        Console.WriteLine("Flashcard not found.");
                    }
                }
            }
        }

        public void EditFlashCard(int flasgcardId, string newFront, string newBack)
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string? query = @"UPDATE FlashCard 
                                SET Front = @newFront,
                                Back = @newBack
                                WHERE Id = @flashcardId";
                
                using(var command =  new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@newFront", newFront);
                    command.Parameters.AddWithValue("@newBack", newBack);
                    command.Parameters.AddWithValue("@flashcardId", flasgcardId);

                    int rows =  command.ExecuteNonQuery();

                    if(rows > 0)
                    {
                        Console.WriteLine("Flashcard updated successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Flashcard not found.");
                    }
                    
                }
            }
        }
    }
}