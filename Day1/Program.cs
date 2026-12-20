
string dir = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
var items = File.ReadAllLines($"{dir}\\items.txt").Select(int.Parse).ToList();

var max = items
    .GroupBy(x => x)
    .OrderByDescending(g => g.Count())
    .Take(3)
    .Aggregate(1, (acc, x) => acc * x.Key);

var min = items
    .GroupBy(x => x)
    .OrderBy(g => g.Count())
    .Take(3)
    .Aggregate(1, (acc, x) => acc * x.Key);

Console.WriteLine($"max: {max}, min: {min}");