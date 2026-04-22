namespace Flashcards.InputValidation
{
    class GetUserInputValidation
    {
        public string GetUserInput(string message)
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