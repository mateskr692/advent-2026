var board = Board.Load("input.txt");

board = board.Repair();
board.WriteLines();

var printTime = board.PrintTime();
Console.WriteLine($"Base print time: {printTime}");