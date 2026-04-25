using Flashcards.InputValidation;
using Flashcards.Services;
namespace Flashcards.UI
{

    class FlashCardMenu
    {
        private GetUserInputValidation InputValidation = new ();
        public void ShowFlashCardMenu()
        {
            var StackService = new StackService();
            var FlashCardService = new FlashcardService();

            Console.Clear();
            Console.WriteLine("Select a STACK");
            StackService.viewStack();

            Console.Write("\n enter the ID of the stack");
            if(!int.TryParse(Console.ReadLine(),out int stackId))
            {
                Console.WriteLine("Invalid input ");
                Console.WriteLine(stackId);
                Console.ReadKey();
                return;
            }

            while(true)
            {
                DisplayFlashCardMenu();
                
                string input = InputValidation.GetUserInput("Please type a number from 0 to 4");

                switch (input)
                {
                    case "0":
                        Console.WriteLine("Returning to Main Menu...\n");
                        MainMenu mainMenu = new MainMenu();
                        mainMenu.WelcomeUser();
                        return;
                    case "1":
                        Console.WriteLine("Enter the Question\n");
                        var Front = Console.ReadLine();

                        Console.WriteLine("Enter the answer\n");
                        var back = Console.ReadLine();

                        if(!string.IsNullOrWhiteSpace(Front) && !string.IsNullOrWhiteSpace(back))
                        {
                            FlashCardService.AddFlashCard(Front, back, stackId);
                        }
                        else
                        {
                            Console.WriteLine("Question and answer cannot be empty. Please try again.");
                        }
                        Console.ReadKey();
                        break;
                    case "2":
                        FlashCardService.ViewFlashCards(stackId);
                        Console.ReadKey();
                        break;
                    case "3":
                        FlashCardService.ViewFlashCards(stackId);

                        Console.WriteLine("\n Enter FlashCard ID To DELETE :");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                        {
                            FlashCardService.ViewFlashCards(stackId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID");
                            Console.ReadKey();
                            break;
                        }
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("==== EDIT FLASHCARD ====\n");

                        FlashCardService.ViewFlashCards(stackId);

                         Console.Write("\nEnter Flashcard ID to edit: ");

                        if (!int.TryParse(Console.ReadLine(), out int editId))
                        {
                            Console.WriteLine("Invalid ID!");
                            Console.ReadKey();
                            break;
                        }       

                    Console.Write("Enter new Question: ");
                    var newFront = Console.ReadLine();

                    Console.Write("Enter new Answer: ");
                    var newBack = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(newFront) || string.IsNullOrWhiteSpace(newBack))
                    {
                        Console.WriteLine("Fields cannot be empty!");
                    }
                    else
                    {
                        FlashCardService.EditFlashCard(editId, newFront, newBack);
                    }

                        Console.ReadKey();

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
            Console.WriteLine("3. Delete FlashCard");
            Console.WriteLine("4. Edit FlashCard");
            Console.WriteLine("0. Return to Stack Menu");

            Console.Write("Please select an option: ");
        }

        
    }
}