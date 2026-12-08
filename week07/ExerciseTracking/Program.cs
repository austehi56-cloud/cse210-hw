using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>
        {
            new Running("03 Nov 2022", 30, 4.8),
            new Cycling("04 Nov 2022", 45, 24.0),
            new Swimming("05 Nov 2022", 40, 20)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}

public class Activity
{
    private readonly string _date;
    private readonly int _minutes;

    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public string Date => _date;
    public int Minutes => _minutes;

    public virtual double GetDistance() => 0;
    public virtual double GetSpeed() => 0;
    public virtual double GetPace() => 0;

    public virtual string GetSummary()
    {
        string activityName = GetType().Name;
        return $"{_date} {activityName} ({_minutes} min): Distance {GetDistance():0.0} km, Speed: {GetSpeed():0.0} kph, Pace: {GetPace():0.0} min per km";
    }
}

public class Running : Activity
{
    private readonly double _distance;

    public Running(string date, int minutes, double distance) : base(date, minutes)
    {
        _distance = distance;
    }

    public override double GetDistance() => _distance;
    public override double GetSpeed() => GetDistance() / Minutes * 60;
    public override double GetPace() => Minutes / GetDistance();
}

public class Cycling : Activity
{
    private readonly double _speed;

    public Cycling(string date, int minutes, double speed) : base(date, minutes)
    {
        _speed = speed;
    }

    public override double GetDistance() => _speed * Minutes / 60;
    public override double GetSpeed() => _speed;
    public override double GetPace() => 60 / _speed;
}

public class Swimming : Activity
{
    private readonly int _laps;

    public Swimming(string date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance() => _laps * 50.0 / 1000.0;
    public override double GetSpeed() => GetDistance() / Minutes * 60;
    public override double GetPace() => Minutes / GetDistance();
}