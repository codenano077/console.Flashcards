using Flashcards.DataBase;
using Flashcards.Models;
using Microsoft.Data.SqlClient;
using Spectre.Console;

namespace Flashcards.Services
{
    class StudyService
    {
        private readonly Database _db = new Database();

        public void StudySession(int stackId)
        {
            var flashcard = GetFlashCards(stackId);

            if (flashcard.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No flashcards found![/]");
                return;
            }

            int score = 0;

            foreach (var card in flashcard)
            {
                AnsiConsole.Clear();

                AnsiConsole.MarkupLine($"[yellow]Question:[/] {card.Front}");
                AnsiConsole.MarkupLine("[grey](Press Enter to reveal answer)[/]");
                Console.ReadLine();

                AnsiConsole.MarkupLine($"[green]Answer:[/] {card.Back}");
                AnsiConsole.Markup("[blue]Did you get it right? (y/n): [/]");
                
                string? input = Console.ReadLine()?.ToLower();

                if (input == "y")
                {
                    score++;
                }
            }

            AnsiConsole.MarkupLine($"\n[bold yellow]Final Score:[/] {score}/{flashcard.Count}");

            SaveSession(stackId, score, flashcard.Count);
        }

        private List<FlashCard> GetFlashCards(int stackId)
        {
            var list = new List<FlashCard>();

            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Flashcard WHERE StackId = @stackId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@stackId", stackId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new FlashCard
                            {
                                Id = reader.GetInt32(0),
                                Front = reader.GetString(1),
                                Back = reader.GetString(2),
                                StackId = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }

            return list;
        }

        private void SaveSession(int stackId, int score, int total)
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = @"INSERT INTO StudySessions (Date, Score, StackId) 
                                 VALUES (@Date, @Score, @StackId)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Date", DateTime.Now);
                    command.Parameters.AddWithValue("@Score", $"{score}/{total}");
                    command.Parameters.AddWithValue("@StackId", stackId);

                    command.ExecuteNonQuery();
                }
            }

            AnsiConsole.MarkupLine("[green]Study session saved successfully![/]");
        }

        public void viewStudySessionData()
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT ss.Date, ss.Score, s.Name
                    FROM StudySessions ss
                    JOIN Stack s ON ss.StackId = s.Id
                    ORDER BY ss.Date DESC";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        AnsiConsole.MarkupLine("[red]No study sessions found[/]");
                        Console.ReadKey();
                        return;
                    }

                    var table = new Table();
                    table.AddColumn("[blue]Date[/]");
                    table.AddColumn("[green]Stack[/]");
                    table.AddColumn("[yellow]Score[/]");

                    while (reader.Read())
                    {
                        var date = Convert.ToDateTime(reader["Date"]).ToShortDateString();
                        var stackName = reader["Name"].ToString();
                        var score = reader["Score"].ToString();

                        table.AddRow(date, stackName, score);
                    }

                    AnsiConsole.Write(table);
                }
            }

            Console.ReadKey();
        }
    }
}