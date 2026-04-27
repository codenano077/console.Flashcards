using Microsoft.Data.SqlClient;
using Flashcards.DataBase;
using Flashcards.Models;
using Spectre.Console;
namespace Flashcards.Services
{
    class StackService
    {
        Database _db = new ();
        public void AddStack(string name) 
        {
            using (var connection = _db.GetConnection())
            {
                connection .Open();

                string query = "INSERT INTO Stack (Name) VALUES (@Name)";

                using (var command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@Name",name);

                    try
                    {
                        command.ExecuteNonQuery();                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]stack with this name already exists.[/]\n");
                    }
                }
            }
        }

        public void DeleteStack(int id)
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM Stack WHERE Id = @Id";
                using (var command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@Id",id);

                    int rowsAffected = command.ExecuteNonQuery();
                    if(rowsAffected > 0)
                    {
                        AnsiConsole.MarkupLine("[green]Stack deleted successfully.[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Stack not found.[/]");
                    }

                }
            }
        }

        public Stack GetStackByID(int id)
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Stack WHERE Id = @Id";

                using (var command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@Id",id);

                    using (var reader = command.ExecuteReader())
                    {
                        if(reader.Read())
                        {
                            return new Stack
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            };
                        }
                    }
                }
            }

            return null;
        }

        public void viewStack()
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Stack";

                using (var command = new SqlCommand(query,connection))
                {
                    using(var reader = command.ExecuteReader())
                    {
                        if(!reader.HasRows)
                        {
                            AnsiConsole.MarkupLine("[red]No Stacks available.[/]");
                            return;
                        }
                        while (reader.Read())
                        {
                            AnsiConsole.MarkupLine($"[blue]ID:[/] {reader.GetInt32(0)}  [green]Name:[/] {reader.GetString(1)}");                        
                        }
                    }
                }
            }
        }

        public Stack GetAllStacks()
        {
            using (var connection = _db.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Stack";

                using (var command = new SqlCommand(query,connection))
                {
                    using(var Reader = command.ExecuteReader())
                    {
                        if(Reader.Read())
                        {
                            return new Stack
                            {
                                Id = Reader.GetInt32(0),
                                Name = Reader.GetString(1)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}