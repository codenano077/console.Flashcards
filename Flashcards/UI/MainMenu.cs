using Flashcards.InputValidation;
using Flashcards.Services;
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
                Console.Clear();
                DisplayMainMenu();

                string input = InputValidation.GetUserInput("please type a number from the 0 to 4 ");

                switch (input)
                {
                    case "0":
                        Console.WriteLine("Goodbye!");
                        Environment.Exit(0);
                        break;
                    case "1":
                        stackMenu.replayStackMenu();
                        break;
                    case "2":
                        
                        flashCardMenu.ShowFlashCardMenu();
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("Select stack\n"); 
                        
                        stackService.viewStack();

                        Console.WriteLine("\nEnter Stack ID");
                        if(int.TryParse(Console.ReadLine(),out int stackid))
                        {
                            studyService.StudySession(stackid);
                        }
                        else
                        {
                            Console.WriteLine("Inavalid Id ");
                        }
                        Console.ReadKey();
                        break;
                    case "4":
                        studyService.viewStudySessionData();
                        Console.ReadKey();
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