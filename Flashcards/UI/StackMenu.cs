namespace Flashcards.UI
{
    class StackMenu
    {
        public void replayStackMenu()
        {
            while (true)
            {
                DisplayStackMenu();

                string input = GetuserInput("please type a number from the 0 to 4 ");

                switch (input)
                {
                    case "0":
                        Console.WriteLine("Returning to Main Menu...");
                        MainMenu mainMenu = new MainMenu();
                        mainMenu.WelcomeUser();
                        return;
                    case "1":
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
        public void DisplayStackMenu()
        {
            Console.WriteLine("Stack Menu");
            Console.WriteLine("1. Create Stack");
            Console.WriteLine("2. View Stacks");
            Console.WriteLine("3. Edit Stack");
            Console.WriteLine("4. Delete Stack");
            Console.WriteLine("0. Return to Main Menu");

            Console.Write("Please select an option: ");
        }

        private string GetuserInput(string message)
        {
            Console.WriteLine(message);
            String? input = Console.ReadLine();

            while (String.IsNullOrEmpty(input))
            {
                Console.WriteLine(message);
                input = Console.ReadLine();
            }
            return input;
        }
    }
}