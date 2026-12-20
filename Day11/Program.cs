using System.Diagnostics;

// NaiveScanner.ScanBackwards(2025);
// NaiveScanner.ScanBackwards(2027);

var analyzer = new Ananlyzer();
analyzer.BuildProgram();
analyzer.FindPositions();

// var stopwatch = Stopwatch.StartNew();
// var sample = 1000000;
// for(int i = 0; i < sample; i++)
//     analyzer.Program(i);
// stopwatch.Stop();

// var estimated = (analyzer.Max - analyzer.Min)/sample*stopwatch.Elapsed;
// Console.WriteLine($"Elapsed: {stopwatch.Elapsed}");
// Console.WriteLine($"Estimated time: {estimated}");