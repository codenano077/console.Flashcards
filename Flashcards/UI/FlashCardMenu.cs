using Flashcards.InputValidation;
using Flashcards.Services;
using Flashcards.DTOs;
using Spectre.Console;

namespace Flashcards.UI
{
    class FlashCardMenu
    {
        private GetUserInputValidation InputValidation = new();

        public void ShowFlashCardMenu()
        {
            var stackService = new StackService();
            var flashCardService = new FlashcardService();

            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[green]Select a STACK[/]");

            stackService.viewStack();

            AnsiConsole.Markup("[yellow]\nEnter the ID of the stack:[/] ");

            if (!int.TryParse(Console.ReadLine(), out int stackId))
            {
                AnsiConsole.MarkupLine("[red]Invalid input[/]");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                AnsiConsole.Clear();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[blue]FlashCard Menu[/]")
                        .AddChoices(new[]
                        {
                            "Create FlashCard",
                            "View FlashCards",
                            "Delete FlashCard",
                            "Edit FlashCard",
                            "Back"
                        }));

                switch (choice)
                {
                    case "Back":
                        AnsiConsole.MarkupLine("[grey]Returning to Main Menu...[/]");
                        new MainMenu().WelcomeUser();
                        return;

                    case "Create FlashCard":
                        var front = AnsiConsole.Ask<string>("[yellow]Enter the Question:[/]");
                        var back = AnsiConsole.Ask<string>("[yellow]Enter the Answer:[/]");

                        if (string.IsNullOrWhiteSpace(front) && !string.IsNullOrWhiteSpace(back))
                        {
                            AnsiConsole.MarkupLine("[red]Question cannot be empty[/]");
                        }
                        else if (!string.IsNullOrWhiteSpace(front) && string.IsNullOrWhiteSpace(back))
                        {
                            AnsiConsole.MarkupLine("[red]Answer cannot be empty[/]");
                        }
                        else if (string.IsNullOrWhiteSpace(front) && string.IsNullOrWhiteSpace(back))
                        {
                            AnsiConsole.MarkupLine("[red]Both fields cannot be empty[/]");
                        }
                        else
                        {
                            var createDto = new CreateFlashCardDTOs
                            {
                                Front = front,
                                Back = back,
                                StackId = stackId
                            };

                            flashCardService.AddFlashCard(createDto);
                            AnsiConsole.MarkupLine("[green]Flashcard added successfully![/]");
                        }

                        Console.ReadKey();
                        break;

                    case "View FlashCards":
                        flashCardService.ViewFlashCards(stackId);
                        Console.ReadKey();
                        break;

                    case "Delete FlashCard":
                        flashCardService.ViewFlashCards(stackId);

                        AnsiConsole.Markup("[yellow]\nEnter FlashCard ID to delete:[/] ");

                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            flashCardService.DeleteFlashCard(id);
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Invalid ID[/]");
                        }

                        Console.ReadKey();
                        break;

                    case "Edit FlashCard":
                        flashCardService.ViewFlashCards(stackId);

                        AnsiConsole.Markup("[yellow]\nEnter FlashCard ID to edit:[/] ");

                        if (!int.TryParse(Console.ReadLine(), out int flashcardId))
                        {
                            AnsiConsole.MarkupLine("[red]Invalid ID[/]");
                            Console.ReadKey();
                            break;
                        }

                        var newFront = AnsiConsole.Ask<string>("[yellow]Enter new Question:[/]");
                        var newBack = AnsiConsole.Ask<string>("[yellow]Enter new Answer:[/]");

                        var updateDto = new UpdateFlashCardDTOs
                        {
                            Id = flashcardId,
                            Front = newFront,
                            Back = newBack
                        };

                        flashCardService.EditFlashCard(updateDto);

                        AnsiConsole.MarkupLine("[green]Flashcard updated successfully![/]");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}