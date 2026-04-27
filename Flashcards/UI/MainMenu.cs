using Flashcards.InputValidation;
using Flashcards.Models;
using Flashcards.Services;
using Spectre.Console;
namespace Flashcards.UI
{
    class MainMenu
    {
        private GetUserInputValidation InputValidation = new ();
        
        internal  void WelcomeUser()
        {
            StackMenu stackMenu = new StackMenu();
            FlashCardMenu flashCardMenu = new FlashCardMenu();
            StudyService study = new StudyService();
            var studyService = new StudyService();
            var stackService = new StackService();

            while(true)
            {
                AnsiConsole.Clear();
                AnsiConsole.Write(
                    new FigletText("Flashcards")
                        .Centered()
                        .Color(Color.Green));
                
                string choice = DisplayMainMenu();

                switch (choice)
                {
                    case "Exit":
                        AnsiConsole.Markup("[red]Goodbye![/]");
                        Console.ReadKey();
                        Environment.Exit(0);
                        break;
                    case "Manage Stacks":
                        stackMenu.ReplayStackMenu();
                        break;
                    case "Manage Flashcards":
                        flashCardMenu.ShowFlashCardMenu();
                        break;
                    case "Study":
                        Console.Clear();
                        var stacks = stackService.GetAllStacks();

                        var select = AnsiConsole.Prompt(
                            new SelectionPrompt<Stack>()
                                .Title("[green]Select a stack[/]")
                                .UseConverter(s => $"{s.Id}. {s.Name}")
                                .AddChoices(stacks));

                        int stackId = select.Id;
                        studyService.StudySession(stackId);
                        break;
                    case "view study Sessions":
                        studyService.viewStudySessionData();
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
        public string DisplayMainMenu()
        {
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow] Select an option[/]")
                    .AddChoices(new[]
                    {
                        "Manage Stacks",
                        "Manage Flashcards",
                        "Study",
                        "view study Sessions",
                        "Exit"
                    })
            );
            return choice;
        }

    }
}