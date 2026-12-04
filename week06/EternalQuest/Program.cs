using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest
{
    public abstract class Goal
    {
        private string _name;
        private string _description;
        private int _points;

        protected Goal(string name, string description, int points)
        {
            _name = name;
            _description = description;
            _points = points;
        }

        public string Name => _name;
        public string Description => _description;
        protected int Points => _points;

        // Returns net points earned (can be positive or negative)
        public abstract int RecordEvent();

        public abstract bool IsComplete();

        public virtual string GetDetailsString()
        {
            string checkbox = IsComplete() ? "[X]" : "[ ]";
            return $"{checkbox} {_name} ({_description})";
        }

        // Serializes goal state into a single line for saving to disk
        public abstract string GetStringRepresentation();

        public static Goal FromStringRepresentation(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                throw new FormatException("Goal line cannot be empty.");
            }

            string[] parts = line.Split(':');
            if (parts.Length != 2)
            {
                throw new FormatException($"Invalid goal format: {line}");
            }

            string typeName = parts[0];
            string[] fields = parts[1].Split('|');

            switch (typeName)
            {
                case nameof(SimpleGoal):
                    return new SimpleGoal(
                        fields[0],
                        fields[1],
                        int.Parse(fields[2]),
                        bool.Parse(fields[3]));

                case nameof(EternalGoal):
                    return new EternalGoal(
                        fields[0],
                        fields[1],
                        int.Parse(fields[2]));

                case nameof(ChecklistGoal):
                    return new ChecklistGoal(
                        fields[0],
                        fields[1],
                        int.Parse(fields[2]),
                        int.Parse(fields[3]),
                        int.Parse(fields[4]),
                        int.Parse(fields[5]));

                case nameof(NegativeGoal):
                    return new NegativeGoal(
                        fields[0],
                        fields[1],
                        int.Parse(fields[2]));

                default:
                    throw new FormatException($"Unknown goal type: {typeName}");
            }
        }
    }

    public class SimpleGoal : Goal
    {
        private bool _isComplete;

        public SimpleGoal(string name, string description, int points, bool isComplete = false)
            : base(name, description, points)
        {
            _isComplete = isComplete;
        }

        public override int RecordEvent()
        {
            if (_isComplete)
            {
                Console.WriteLine("This goal is already completed. No additional points awarded.");
                return 0;
            }

            _isComplete = true;
            Console.WriteLine($"Congratulations! You completed '{Name}' and earned {Points} points!");
            return Points;
        }

        public override bool IsComplete() => _isComplete;

        public override string GetStringRepresentation()
        {
            return $"{nameof(SimpleGoal)}:{Name}|{Description}|{Points}|{_isComplete}";
        }
    }

    public class EternalGoal : Goal
    {
        public EternalGoal(string name, string description, int points)
            : base(name, description, points)
        {
        }

        public override int RecordEvent()
        {
            Console.WriteLine($"Way to go! You recorded '{Name}' and earned {Points} points!");
            return Points;
        }

        public override bool IsComplete() => false;

        public override string GetDetailsString()
        {
            return $"[∞] {Name} ({Description}) -- Eternal Goal";
        }

        public override string GetStringRepresentation()
        {
            return $"{nameof(EternalGoal)}:{Name}|{Description}|{Points}";
        }
    }

    public class ChecklistGoal : Goal
    {
        private int _amountCompleted;
        private int _target;
        private int _bonus;

        public ChecklistGoal(
            string name,
            string description,
            int points,
            int target,
            int bonus,
            int amountCompleted = 0)
            : base(name, description, points)
        {
            _target = Math.Max(1, target);
            _bonus = bonus;
            _amountCompleted = Math.Max(0, amountCompleted);
        }

        public override int RecordEvent()
        {
            if (IsComplete())
            {
                Console.WriteLine("You have already completed this checklist goal and claimed its bonus.");
                return 0;
            }

            _amountCompleted++;
            int totalEarned = Points;

            if (_amountCompleted >= _target)
            {
                totalEarned += _bonus;
                Console.WriteLine(
                    $"Awesome! You completed '{Name}' ({_amountCompleted}/{_target}) and earned {Points} points plus a {_bonus}-point bonus!");
            }
            else
            {
                Console.WriteLine(
                    $"Great progress on '{Name}'! You earned {Points} points ({_amountCompleted}/{_target} completed).");
            }

            return totalEarned;
        }

        public override bool IsComplete() => _amountCompleted >= _target;

        public override string GetDetailsString()
        {
            string checkbox = IsComplete() ? "[X]" : "[ ]";
            return $"{checkbox} {Name} ({Description}) -- Completed {_amountCompleted}/{_target} times";
        }

        public override string GetStringRepresentation()
        {
            return $"{nameof(ChecklistGoal)}:{Name}|{Description}|{Points}|{_target}|{_bonus}|{_amountCompleted}";
        }
    }

    public class NegativeGoal : Goal
    {
        // Stores penalty as a positive value internally and applies it as negative points
        public NegativeGoal(string name, string description, int penaltyPoints)
            : base(name, description, Math.Abs(penaltyPoints))
        {
        }

        public override int RecordEvent()
        {
            Console.WriteLine($"Recorded setback for '{Name}'. You lose {Points} points—shake it off and keep trying!");
            return -Points;
        }

        public override bool IsComplete() => false;

        public override string GetDetailsString()
        {
            return $"[-] {Name} ({Description}) -- Habit to avoid (-{Points} pts)";
        }

        public override string GetStringRepresentation()
        {
            return $"{nameof(NegativeGoal)}:{Name}|{Description}|{Points}";
        }
    }

    public class QuestManager
    {
        private readonly List<Goal> _goals = new List<Goal>();
        private int _score;

        public int Score => _score;

        public int GetLevel()
        {
            // Every 1,000 points above 0 advances a level (minimum Level 1)
            return _score <= 0 ? 1 : (_score / 1000) + 1;
        }

        public string GetTitle()
        {
            int level = GetLevel();
            return level switch
            {
                1 => "Seeker",
                2 => "Disciple",
                3 => "Pathfinder",
                4 => "Guardian",
                5 => "Champion",
                _ => "Eternal Vanguard"
            };
        }

        public void DisplayPlayerInfo()
        {
            Console.WriteLine($"\nScore: {_score} pts | Level {GetLevel()} ({GetTitle()})");
        }

        public void ListGoalNames()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("No goals available yet.");
                return;
            }

            Console.WriteLine("\nYour Goals:");
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].Name}");
            }
        }

        public void ListGoalDetails()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("\nNo goals created yet. Choose 'Create New Goal' to get started.");
                return;
            }

            Console.WriteLine("\nThe goals are:");
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
            }
        }

        public void CreateGoal()
        {
            Console.WriteLine("\nThe types of Goals are:");
            Console.WriteLine("  1. Simple Goal (one-time completion)");
            Console.WriteLine("  2. Eternal Goal (repeatable forever)");
            Console.WriteLine("  3. Checklist Goal (complete X times for a bonus)");
            Console.WriteLine("  4. Negative Goal (lose points for an unwanted habit)");
            Console.Write("Which type of goal would you like to create? ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            Console.Write("What is the name of your goal? ");
            string name = ReadNonEmptyInput("Goal name");

            Console.Write("What is a short description of it? ");
            string description = ReadNonEmptyInput("Description");

            int points = choice == "4"
                ? ReadPositiveInt("How many points should be deducted for this habit? ")
                : ReadPositiveInt("How many points are associated with this goal? ");

            Goal createdGoal = choice switch
            {
                "1" => new SimpleGoal(name, description, points),
                "2" => new EternalGoal(name, description, points),
                "3" => CreateChecklistGoal(name, description, points),
                "4" => new NegativeGoal(name, description, points),
                _ => null
            };

            if (createdGoal == null)
            {
                Console.WriteLine("Invalid goal type selected.");
                return;
            }

            _goals.Add(createdGoal);
            Console.WriteLine("Goal added to your Eternal Quest!");
        }

        private ChecklistGoal CreateChecklistGoal(string name, string description, int points)
        {
            int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
            return new ChecklistGoal(name, description, points, target, bonus);
        }

        public void RecordEvent()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("You have no goals to record yet.");
                return;
            }

            ListGoalNames();
            int index = ReadIntInRange("Which goal did you accomplish? ", 1, _goals.Count) - 1;

            int previousLevel = GetLevel();
            int delta = _goals[index].RecordEvent();
            _score += delta;
            int newLevel = GetLevel();

            Console.WriteLine($"Current Score: {_score} pts");

            if (newLevel > previousLevel)
            {
                Console.WriteLine($"*** LEVEL UP! You reached Level {newLevel}: {GetTitle()}! ***");
            }
        }

        public void SaveGoals()
        {
            Console.Write("What is the filename for the goal file (e.g., quest.txt)? ");
            string filename = ReadNonEmptyInput("Filename");

            try
            {
                using StreamWriter outputFile = new StreamWriter(filename);
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }

                Console.WriteLine($"Saved {_goals.Count} goal(s) and score ({_score}) to '{filename}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving file: {ex.Message}");
            }
        }

        public void LoadGoals()
        {
            Console.Write("What is the filename for the goal file? ");
            string filename = ReadNonEmptyInput("Filename");

            if (!File.Exists(filename))
            {
                Console.WriteLine($"File '{filename}' was not found.");
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(filename);
                if (lines.Length == 0)
                {
                    Console.WriteLine("The file is empty.");
                    return;
                }

                int loadedScore = int.Parse(lines[0]);
                List<Goal> loadedGoals = new List<Goal>();

                for (int i = 1; i < lines.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(lines[i]))
                    {
                        loadedGoals.Add(Goal.FromStringRepresentation(lines[i]));
                    }
                }

                _score = loadedScore;
                _goals.Clear();
                _goals.AddRange(loadedGoals);

                Console.WriteLine($"Loaded {_goals.Count} goal(s) and score ({_score}) from '{filename}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading file: {ex.Message}");
            }
        }

        private static string ReadNonEmptyInput(string fieldName)
        {
            while (true)
            {
                string input = Console.ReadLine()?.Trim() ?? "";
                if (!string.IsNullOrEmpty(input))
                {
                    return input;
                }
                Console.Write($"{fieldName} cannot be blank. Please enter again: ");
            }
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Please enter a positive whole number.");
            }
        }

        private static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Please enter a number between {min} and {max}.");
            }
        }
    }

    internal class Program
    {
        private static void Main()
        {
            QuestManager quest = new QuestManager();
            bool running = true;

            Console.WriteLine("Welcome to the Eternal Quest Program!");

            while (running)
            {
                quest.DisplayPlayerInfo();

                Console.WriteLine("\nMenu Options:");
                Console.WriteLine("  1. Create New Goal");
                Console.WriteLine("  2. List Goals");
                Console.WriteLine("  3. Save Goals");
                Console.WriteLine("  4. Load Goals");
                Console.WriteLine("  5. Record Event");
                Console.WriteLine("  6. Quit");
                Console.Write("Select a choice from the menu: ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        quest.CreateGoal();
                        break;
                    case "2":
                        quest.ListGoalDetails();
                        break;
                    case "3":
                        quest.SaveGoals();
                        break;
                    case "4":
                        quest.LoadGoals();
                        break;
                    case "5":
                        quest.RecordEvent();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Keep pressing forward on your quest. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Please select a valid option (1-6).");
                        break;
                }
            }
        }
    }
}
