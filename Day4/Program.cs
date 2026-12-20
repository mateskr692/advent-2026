var lines = File.ReadAllLines("items.txt");

var instructions = 0;
foreach(var line in lines)
{
    var smallest = SmallestSequance(line);
    Console.WriteLine($"line: {line}; pattern: {smallest}");
    instructions += smallest.Length;
}
Console.WriteLine($"Fewest instructions: {instructions}");


string SmallestSequance(string line)
{
    line = line.Trim('?');
    if(string.IsNullOrEmpty(line))
        return "?";

    string pattern = line[..1];
    while(true)
    {
        var result = TestPattern(line, pattern.ToCharArray());
        if(result is not null)
            return result;

        pattern += '?';
    }
}

string? TestPattern(string line, char[] pattern)
{
    for(int i = 0; i < line.Length; i++)
    {
        if(line[i] == '?')
            continue;
        if(line[i] == pattern[i % pattern.Length])
            continue;
        if(pattern[i % pattern.Length] != '?')
            return null;

        pattern[i % pattern.Length] = line[i];
    }
    return new string(pattern);
}
