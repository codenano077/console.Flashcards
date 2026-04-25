using Microsoft.Data.SqlClient;
using Flashcards.DataBase;
using Flashcards.DTOs;
namespace Flashcards.Services
{
    class FlashcardService
    {
        private readonly Database _db = new Database();

        public void AddFlashCard(CreateFlashCardDTOs dto)
        {

            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = @"INSERT INTO Flashcard (Front, Back , StackId) VALUES (@Front, @Back, @StackId)";

                using( var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Front", dto.Front);
                    command.Parameters.AddWithValue("@Back", dto.Back);
                    command.Parameters.AddWithValue("@StackId", dto.StackId);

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

        public void EditFlashCard(UpdateFlashCardDTOs dto)
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string? query = @"UPDATE FlashCard 
                                SET Front = @front,
                                Back = @back
                                WHERE Id = @id";
                
                using(var command =  new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@front", dto.Front);
                    command.Parameters.AddWithValue("@back", dto.Back);
                    command.Parameters.AddWithValue("@id", dto.Id);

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