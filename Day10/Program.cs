Maze.Load("input.txt");

ulong score = 1;
foreach(var maze in Maze.All)
{
    var min = maze.GetFewestInstructionsInBroadcast();
    Console.WriteLine($"Fewest instructions: {min}");
    score *= (ulong)min;
}
Console.WriteLine($"Total score: {score}");
