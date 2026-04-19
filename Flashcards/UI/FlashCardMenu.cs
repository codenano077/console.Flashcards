using Flashcards.InputValidation;
namespace Flashcards.UI
{

    class FlashCardMenu
    {
        private GetUserInputValidation InputValidation = new ();
        public void replayFlashCardMenu()
        {
            while(true)
            {
                DisplayFlashCardMenu();
                
                string input = InputValidation.GetUserInput("Please type a number from 0 to 4");

                switch (input)
                {
                    case "0":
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

        public void DisplayFlashCardMenu()
        {
            Console.WriteLine("FlashCard Menu");
            Console.WriteLine("1. Create FlashCard");
            Console.WriteLine("2. View FlashCards");
            Console.WriteLine("3. Edit FlashCard");
            Console.WriteLine("4. Delete FlashCard");
            Console.WriteLine("0. Return to Stack Menu");

            Console.Write("Please select an option: ");
        }

        
    }
}