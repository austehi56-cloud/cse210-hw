using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Threading;

namespace Mindfulness;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, int> sessionCounts = new Dictionary<string, int>
        {
            { "Breathing Activity", 0 },
            { "Reflection Activity", 0 },
            { "Listing Activity", 0 }
        };

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View session summary");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    sessionCounts["Breathing Activity"]++;
                    break;

                case "2":
                    ReflectionActivity reflection = new ReflectionActivity();
                    reflection.Run();
                    sessionCounts["Reflection Activity"]++;
                    break;

                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    sessionCounts["Listing Activity"]++;
                    break;

                case "4":
                    Console.Clear();
                    Console.WriteLine("Session Activity Summary:");
                    foreach (var entry in sessionCounts)
                    {
                        Console.WriteLine($"  - {entry.Key}: {entry.Value} completed");
                    }
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ReadKey(true);
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("\nPlease enter a valid option (1-5).");
                    System.Threading.Thread.Sleep(1500);
                    break;
            }
        }
    }
}




public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    protected static readonly Random RandomGenerator = new Random();

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 30;
    }

    protected string Name => _name;
    protected int Duration => _duration;

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n");
        Console.WriteLine($"{_description}\n");
        Console.Write("How long, in seconds, would you like for your session? ");

        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a positive number of seconds: ");
        }

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(4);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!!");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(4);
    }

    public void ShowSpinner(int seconds)
    {
        string[] frames = { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(frames[index % frames.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            index++;
        }
    }

    public void ShowCountdown(int seconds)
    {
        for (int i = seconds; i >= 1; i--)
        {
            string text = i.ToString();
            Console.Write(text);
            Thread.Sleep(1000);
            Console.Write(new string('\b', text.Length) + new string(' ', text.Length) + new string('\b', text.Length));
        }
    }

    protected static string GetNextFromPool(List<string> masterList, Queue<string> activePool)
    {
        if (activePool.Count == 0)
        {
            List<string> copy = new List<string>(masterList);
            for (int i = copy.Count - 1; i > 0; i--)
            {
                int j = RandomGenerator.Next(i + 1);
                (copy[i], copy[j]) = (copy[j], copy[i]);
            }

            foreach (string item in copy)
            {
                activePool.Enqueue(item);
            }
        }

        return activePool.Dequeue();
    }
}


public class BreathingActivity : Activity
{
    private const int InhaleSeconds = 4;
    private const int ExhaleSeconds = 6;

    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

#nullable enable
    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);
        bool breatheIn = true;

        Console.WriteLine();
        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingSeconds <= 0)
            {
                break;
            }

            int targetCycleSeconds = breatheIn ? InhaleSeconds : ExhaleSeconds;
            int actualSeconds = Math.Min(targetCycleSeconds, remainingSeconds);

            string prompt = breatheIn ? "Breathe in..." : "Breathe out...";
            Console.Write($"{prompt}");
            ShowCountdown(actualSeconds);
            Console.WriteLine();

            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}
public class ReflectionActivity : Activity
{
    private readonly List<string> _prompts;
    private readonly List<string> _questions;
    private readonly Queue<string> _promptPool;
    private readonly Queue<string> _questionPool;

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };

        _promptPool = new Queue<string>();
        _questionPool = new Queue<string>();
    }

    public void Run()
    {
        DisplayStartingMessage();

        string selectedPrompt = GetNextFromPool(_prompts, _promptPool);
        Console.WriteLine("\nConsider the following prompt:\n");
        Console.WriteLine($" --- {selectedPrompt} ---\n");
        Console.WriteLine("When you have something in mind, press enter to continue.");
        Console.ReadLine();

        Console.WriteLine("Now ponder on each of the following questions as they related to this experience.");
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.Clear();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);
        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingSeconds <= 0)
            {
                break;
            }

            string question = GetNextFromPool(_questions, _questionPool);
            Console.Write($"\n> {question} ");
            ShowSpinner(Math.Min(8, remainingSeconds));
        }

        DisplayEndingMessage();
    }
}



public class ListingActivity : Activity
{
    private readonly List<string> _prompts;
    private readonly Queue<string> _promptPool;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };

        _promptPool = new Queue<string>();
    }

    public void Run()
    {
        DisplayStartingMessage();

        string selectedPrompt = GetNextFromPool(_prompts, _promptPool);
        Console.WriteLine("\nList as many responses you can to the following prompt:");
        Console.WriteLine($" --- {selectedPrompt} ---");
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.WriteLine();

        int itemCount = 0;
        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string? response = ReadLineUntil(endTime);
            if (response == null)
            {
                break;
            }

            if (!string.IsNullOrWhiteSpace(response))
            {
                itemCount++;
            }
        }

        Console.WriteLine($"\nYou listed {itemCount} items!");
        DisplayEndingMessage();
    }

    private static string? ReadLineUntil(DateTime deadline)
    {
        List<char> buffer = new List<char>();

        while (DateTime.Now < deadline)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return new string(buffer.ToArray());
                }

                if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (buffer.Count > 0)
                    {
                        buffer.RemoveAt(buffer.Count - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    buffer.Add(keyInfo.KeyChar);
                    Console.Write(keyInfo.KeyChar);
                }
            }
            else
            {
                System.Threading.Thread.Sleep(50);
            }
        }

        Console.WriteLine();
        return null;
    }
#nullable restore
}

