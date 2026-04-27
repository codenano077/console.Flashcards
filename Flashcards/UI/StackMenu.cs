using Flashcards.InputValidation;
using Flashcards.Services;
using Spectre.Console;

namespace Flashcards.UI
{
    class StackMenu
    {
        private GetUserInputValidation InputValidation = new();
        private StackService stackService = new();

        public void ReplayStackMenu()
        {
            while (true)
            {
                AnsiConsole.Clear();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[green]Stack Menu[/]")
                        .AddChoices(new[]
                        {
                            "Create Stack",
                            "View Stacks",
                            "Delete Stack",
                            "Back"
                        }));

                switch (choice)
                {
                    case "Back":
                        AnsiConsole.MarkupLine("[grey]Returning to Main Menu...[/]");
                        new MainMenu().WelcomeUser();
                        return;

                    case "Create Stack":
                        var name = AnsiConsole.Ask<string>("[yellow]Enter stack name:[/]");

                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            stackService.AddStack(name);
                            AnsiConsole.MarkupLine("[green]Stack added successfully![/]");
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Stack name cannot be empty[/]");
                        }

                        Console.ReadKey();
                        break;

                    case "View Stacks":
                        AnsiConsole.Clear();
                        AnsiConsole.MarkupLine("[blue]===== View Stacks =====[/]\n");

                        stackService.viewStack();

                        AnsiConsole.MarkupLine("\n[grey]Press any key to return...[/]");
                        Console.ReadKey();
                        break;

                    case "Delete Stack":
                        AnsiConsole.Clear();
                        AnsiConsole.MarkupLine("[red]==== Delete Stack ====[/]\n");

                        stackService.viewStack();

                        AnsiConsole.Markup("[yellow]\nEnter Stack ID to delete:[/] ");

                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            AnsiConsole.MarkupLine("[red]Invalid ID[/]");
                            Console.ReadKey();
                            break;
                        }

                        var stack = stackService.GetStackByID(id);

                        if (stack == null)
                        {
                            AnsiConsole.MarkupLine("[red]Stack not found[/]");
                            Console.ReadKey();
                            break;
                        }

                        bool confirm = AnsiConsole.Confirm(
                            $"Are you sure you want to delete [red]{stack.Name}[/]?");

                        if (confirm)
                        {
                            stackService.DeleteStack(id);
                            AnsiConsole.MarkupLine("[green]Stack deleted successfully![/]");
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[grey]Deletion cancelled[/]");
                        }

                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}