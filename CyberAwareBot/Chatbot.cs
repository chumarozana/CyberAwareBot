using CybersecurityChatbot;
using System;
using System.Collections.Generic;

namespace CybersecurityChatAwarebot
{
    public class ChatBot
    {
        private string _userName;
        private ResponseEngine _responseEngine;

        public ChatBot(string name)
        {
            _userName = name;
            _responseEngine = new ResponseEngine();
        }

        public void StartChat()
        {
            bool running = true;

            while (running)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"\n💬 {_userName}, ask me anything about cybersecurity: ");
                Console.ResetColor();

                string userInput = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(userInput))
                {
                    UIManager.ShowError("I didn't catch that. Please type something!");
                    continue;
                }

                if (userInput == "exit" || userInput == "quit" || userInput == "goodbye" || userInput == "q")
                {
                    UIManager.ShowExitMessage(_userName);  // Fixed: ShowExitMessage not DisplayExitMessage
                    running = false;
                    break;
                }

                string response = _responseEngine.GetResponse(userInput, _userName);
                UIManager.ShowBotResponse(response);  // Fixed: ShowBotResponse not DisplayBotResponse
            }
        }
    }
}