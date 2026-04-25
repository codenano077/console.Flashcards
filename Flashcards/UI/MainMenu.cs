using Flashcards.InputValidation;
namespace Flashcards.UI
{
    class MainMenu
    {
        private GetUserInputValidation InputValidation = new ();
        internal  void WelcomeUser()
        {
            while(true)
            {
                DisplayMainMenu();

                string input = InputValidation.GetUserInput("please type a number from the 0 to 4 ");

                switch (input)
                {
                    case "0":
                        Console.WriteLine("Goodbye!");
                        Environment.Exit(0);
                        break;
                    case "1":
                        StackMenu stackMenu = new StackMenu();
                        stackMenu.replayStackMenu();
                        break;
                    case "2":
                        FlashCardMenu flashCardMenu = new FlashCardMenu();
                        flashCardMenu.ShowFlashCardMenu();
                        break;
                    case "3":

                        break;
                    case "4":
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
        public void DisplayMainMenu()
        {
            Console.WriteLine("Welcome to Flashcards!");
            Console.WriteLine("0. Exit");
            Console.WriteLine("1. Manage Stacks");
            Console.WriteLine("2. Manage Flashcards");
            Console.WriteLine("3. Study Flashcards");
            Console.WriteLine("4. View Study Session Data");

            Console.Write("Please select an option: ");
        }

    }
}