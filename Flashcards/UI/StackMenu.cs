using Flashcards.InputValidation;
using Flashcards.Services;
namespace Flashcards.UI
{
    class StackMenu
    {
        private GetUserInputValidation InputValidation = new ();
        private StackService stackService = new ();
        public void replayStackMenu()
        {
            while (true)
            {
                Console.Clear();
                DisplayStackMenu();

                string input = InputValidation.GetUserInput("please type a number from the 0 to 3 ");

                switch (input)
                {
                    case "0":
                        Console.WriteLine("Returning to Main Menu...");
                        MainMenu mainMenu = new MainMenu();
                        mainMenu.WelcomeUser();
                        return;
                    case "1":
                        Console.WriteLine("Create a Stack");
                        var name = Console.ReadLine();
                        if(!string.IsNullOrWhiteSpace(name))
                        {
                            stackService.AddStack(name);
                        }
                        else
                        {
                            Console.WriteLine("Stack name cannot be empty. Please try again.");
                        }
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("===== View Stacks =====\n");
                        stackService.viewStack();
                        Console.WriteLine("\nPress any key to return to the Stack Menu...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("==== Delete Stack ====\n");

                        stackService.viewStack();
                        Console.WriteLine("\n Enter the ID to delete the stack");

                        if(!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Invalid ID");
                            Console.ReadKey();
                            break;
                        }

                        var stack = stackService.GetStackByID(id);
                        if(stack == null)
                        {
                            Console.WriteLine("Stack not found");
                            Console.ReadKey();
                            break;
                        }

                        Console.WriteLine($"Are you sure you want to delete the stack '{stack.Name}'? (y/n)");
                        string? confirmation = Console.ReadLine();
                        if(confirmation.ToLower() == "y")
                        {
                            stackService.DeleteStack(id);
                        }
                        else
                        {
                            Console.WriteLine("Deletion cancelled.");
                        }

                        Console.WriteLine("\nPress any key to return to the Stack Menu...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
        public void DisplayStackMenu()
        {
            Console.WriteLine("Stack Menu");
            Console.WriteLine("1. Create Stack");
            Console.WriteLine("2. View Stacks");
            Console.WriteLine("3. Delete Stack");
            Console.WriteLine("0. Return to Main Menu");

            Console.Write("Please select an option: ");
        }
    }
}