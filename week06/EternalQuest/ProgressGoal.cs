using System;

public class ProgressGoal : Goal
{
    private int _currentProgress;
    private int _targetProgress;
    private int _bonus;
    private string _unit;

    // Constructor for creating a new ProgressGoal
    public ProgressGoal(string name, string description, int pointsPerUnit, int targetProgress, int bonus, string unit)
        : base(name, description, pointsPerUnit)
    {
        _currentProgress = 0;
        _targetProgress = targetProgress;
        _bonus = bonus;
        _unit = unit;
    }

    // Constructor for loading a saved ProgressGoal from a file
    public ProgressGoal(string name, string description, int pointsPerUnit, int bonus, int targetProgress, int currentProgress, string unit)
        : base(name, description, pointsPerUnit)
    {
        _bonus = bonus;
        _targetProgress = targetProgress;
        _currentProgress = currentProgress;
        _unit = unit;
    }

    public override int RecordEvent()
    {
        bool wasAlreadyComplete = IsComplete();

        Console.Write($"How many {_unit} did you complete? ");
        int addedAmount = int.Parse(Console.ReadLine());

        _currentProgress += addedAmount;
        int totalEarned = addedAmount * _points;

        // Award the completion bonus the first time the target is reached
        if (!wasAlreadyComplete && IsComplete())
        {
            totalEarned += _bonus;
            Console.WriteLine($"Goal target reached! You earned a {_bonus}-point bonus!");
        }

        return totalEarned;
    }

    public override bool IsComplete()
    {
        return _currentProgress >= _targetProgress;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Progress: {_currentProgress}/{_targetProgress} {_unit}";
    }

    public override string GetStringRepresentation()
    {
        return $"ProgressGoal:{GetShortName()},{GetDescription()},{_points},{_bonus},{_targetProgress},{_currentProgress},{_unit}";
    }
}