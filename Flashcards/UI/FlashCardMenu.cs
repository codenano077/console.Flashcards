using Flashcards.InputValidation;
using Flashcards.Services;
using Flashcards.DTOs;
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
                Console.Clear();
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

                        if(string.IsNullOrWhiteSpace(Front) && !string.IsNullOrWhiteSpace(back))
                        {
                            Console.WriteLine("Question cannot be empty. Please try again.");
                        }
                        else if(!string.IsNullOrWhiteSpace(Front) && string.IsNullOrWhiteSpace(back))
                        {
                            Console.WriteLine("Answer cannot be empty. Please try again.");
                        }
                        else
                        {
                            Console.WriteLine("Question and answer cannot be empty. Please try again.");
                        }
                        var  createDto = new CreateFlashCardDTOs
                        {
                            Front = Front,
                            Back = back,
                            StackId = stackId
                        };
                        FlashCardService.AddFlashCard(createDto);
                        Console.ReadKey();
                        break;
                    case "2":
                        FlashCardService.ViewFlashCards(stackId);
                        Console.ReadKey();
                        break;
                    case "3":
                        FlashCardService.ViewFlashCards(stackId);

                        Console.WriteLine("\n Enter FlashCard ID To DELETE :");
                        if(int.TryParse(Console.ReadLine(), out int id))
                        {
                            FlashCardService.DeleteFlashCard(id);
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID");
                            Console.ReadKey();
                            break;
                        }
                        break;
                    case "4":
                        FlashCardService.ViewFlashCards(stackId);
                        Console.WriteLine("\nEnter FlashCard ID To EDIT :");
                        if(!int.TryParse(Console.ReadLine(), out int flashcardId))
                        {
                            Console.WriteLine("Invalid ID");
                            Console.ReadKey();
                            break;
                        }

                        Console.WriteLine("Enter the new Question\n");
                        var newFront = Console.ReadLine();
                        Console.WriteLine("Enter the new answer\n");
                        var newBack = Console.ReadLine();

                        var updateDto = new UpdateFlashCardDTOs
                        {
                            Id = flashcardId,
                            Front = newFront,
                            Back = newBack
                        };

                        FlashCardService.EditFlashCard(updateDto);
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