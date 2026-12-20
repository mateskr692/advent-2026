Display Append(Display display, char value)
{
    var sequence = display.Sequence + $"[{value}]";

    if(display.Value.Length == 4)
        return new(display.Value, sequence);
    if(display.Value == "0")
        return new(value.ToString(), sequence);

    return new(display.Value + value.ToString(), sequence);
}

Display Multiply(Display display, char value)
{
    var sequence = display.Sequence + $"[*{value}]";

    var numeric = Convert.ToInt32(display.Value);
    var result = (numeric * (value - '0')).ToString();

    if(result.Length > 4)
        return new(display.Value, sequence);
    return new(result, sequence);
}

Display Divide(Display display, char value)
{
    var sequence = display.Sequence + $"[/{value}]";

    var numeric = Convert.ToInt32(display.Value);
    var result = (numeric / (value - '0')).ToString();

    return new(result, sequence);
}

Display Replace(Display display, char before, char after)
{
    var sequence = display.Sequence + $"[{before}->{after}]";
    return new(display.Value.Replace(before, after), sequence);
}

Display ToOctal(Display display)
{
    var sequence = display.Sequence + "[oct]";

    if(display.Value == "0")
        return new(display.Value, sequence);

    var numeric = Convert.ToInt32(display.Value);
    var result = Convert.ToString(numeric, 8);
    
    if(result.Length > 4)
        return new(display.Value, sequence);
    return new(result, sequence);
}

Display Backspace(Display display)
{
    var sequence = display.Sequence + "[bksp]";
    
    var cut = display.Value[..^1];
    var result = cut == "" ? "0" : cut;
    return new(result, sequence);
}

List<Func<Display, Display>> ParseButtons(string input)
{
    List<Func<Display, Display>> buttons = [];
    foreach(var button in input[1..^1].Split("] ["))
    {
        if(button == "bksp")
            buttons.Add(Backspace);
        
        else if(button == "oct")
            buttons.Add(ToOctal);

        else if(button.Contains("->"))
            buttons.Add(d => Replace(d, button[0], button[^1]));
        
        else if(button[0] == '*')
            buttons.Add(d => Multiply(d, button[1]));

        else if(button[0] == '/')
            buttons.Add(d => Divide(d, button[1]));

        else
            buttons.Add(d => Append(d, button[0]));
    }
    
    return buttons;
}


void Solve(string input)
{
    var buttons = ParseButtons(input);
    List<Display> displayValues = [new("0", "")];

    List<Display> newlyFound = [];
    List<Display> previouslyFound = [..displayValues];
    int depth = 1;
    
    while(previouslyFound.Count > 0)
    {
        // if(depth > 3) break;
        
        foreach(var button in buttons)
        foreach(var display in previouslyFound)
        {
            var after = button(display);
            if(!displayValues.Any(d => d.Value == after.Value))
            {
                displayValues.Add(after);
                newlyFound.Add(after);
            }
        }

        previouslyFound = [..newlyFound];
        newlyFound.Clear();
        depth++;
    }

    var sum = displayValues.Aggregate(0, (total,x) => total += Convert.ToInt32(x.Value));

    foreach(var number in displayValues.OrderBy(x => Convert.ToInt32(x.Value)))
        Console.WriteLine($"{number.Value}: {number.Sequence}");

    Console.WriteLine($"Sum: {sum}");
    Console.WriteLine($"Longest sequence: {depth-1}");
}

var input = "[1->9] [0->7] [bksp] [*6] [*9] [9] [2] [oct] [/3]";
Solve(input);

public record struct Display(string Value, string Sequence);