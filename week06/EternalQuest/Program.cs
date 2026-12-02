using System;

// Added a new ProgressGoal derived class that allows users to track incremental progress
// toward a large target using custom units (e.g., miles run or pages read), earning points
// per unit recorded and receiving a completion bonus once the target amount is reached.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}