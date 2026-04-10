using System;

namespace CybersecurityChatAwarebot
{
    class Program
    {
        static void Main(string[] args)  // Fixed: void not Range
        {
            Console.Title = "Cybersecurity Awareness Bot";
            Console.WindowWidth = 100;
            Console.WindowHeight = 40;

            // Show header
            UIManager.ShowHeader();  // Fixed: removed double dot

            // Play voice greeting
            UIManager.PlayVoiceGreeting();  // Fixed: removed double dot

            // Get user name with validation
            string userName = GetValidatedUserName();

            // Clear screen and show header again
            Console.Clear();
            UIManager.ShowHeader();  // Fixed: removed double dot

            // Welcome message with typing effect
            UIManager.TypeText($"\nWelcome, {userName}! I'm your Cybersecurity Awareness Assistant.\n");
            UIManager.ShowDivider();  // Fixed: removed double dot

            // Create and start chatbot with the user's name
            ChatBot bot = new ChatBot(userName);
            bot.StartChat();
        }

        static string GetValidatedUserName()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\n📝 Enter your name: ");
                Console.ResetColor();

                string input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input) && input.Length >= 2)
                {
                    return input;
                }

                UIManager.ShowError("Please enter a valid name (at least 2 characters).");  // Fixed: removed double dot
            }
        }
    }
}