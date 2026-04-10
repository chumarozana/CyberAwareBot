
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Media;
using System.Threading;
using System;
using System.Media;
using System.Threading;

public class UIManager
{
    public static void ShowHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("==================================================");
        Console.WriteLine("        CYBERSECURITY AWARENESS CHATBOT");
        Console.WriteLine("==================================================");

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(@"
   ____      _               ____                      _
  / ___| ___| |__   ___     / ___|__ _ _ __ ___  _ __| |_
 | |  _ / _ \ '_ \ / _ \   | |   / _` | '_ ` _ \| '_ \ __|
 | |_| |  __/ |_) |  __/   | |__| (_| | | | | | | |_) | |_
  \____|\___|_.__/ \___|    \____\__,_|_| |_| |_| .__/ \__|
                                                |_|
        ");

        Console.WriteLine("--------------------------------------------------\n");
        Console.ResetColor();
    }

    public static void PlayVoiceGreeting()
    {
        try
        {
            var player = new SoundPlayer("Assets/greeting.wav");
            player.PlaySync();
        }
        catch
        {
            Console.WriteLine("Voice greeting unavailable.\n");
        }
    }

    public static void TypeText(string text)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(15);
        }
        Console.WriteLine();
    }

    public static void ShowDivider()
    {
        Console.WriteLine("\n--------------------------------------------------\n");
    }

    // ========== MISSING METHODS ADDED BELOW ==========

    public static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n⚠️ {message}");
        Console.ResetColor();
    }

    public static void ShowExitMessage(string name)
    {
        Console.Clear();
        ShowHeader();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nThank you for learning with me, {name}! 🔒");
        Console.WriteLine("Remember: Stay vigilant, stay safe, stay cyber-aware!");
        Console.WriteLine("\nGoodbye! 👋");
        Console.ResetColor();
    }

    public static void ShowBotResponse(string response)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"\n🤖 BOT: {response}");
        Console.ResetColor();
        ShowDivider();
    }
}