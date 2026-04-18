
namespace Flashcards.UI
{
    class MainMenu
    {
        internal  void WelcomeUser()
        {
            while(true)
            {
                DisplayMainMenu();

                string input = GetuserInput("please type a number from the 0 to 4 ");

                switch (input)
                {
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    case "1":
                        StackMenu stackMenu = new StackMenu();
                        stackMenu.DisplayStackMenu();
                        break;
                    case "2":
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

        private string GetuserInput(string message)
        {
            Console.WriteLine(message);
            String? input = Console.ReadLine();

            while(String.IsNullOrEmpty(input))
            {
                Console.WriteLine(message);
                input = Console.ReadLine();
            }
            return input;
        }
    }
}