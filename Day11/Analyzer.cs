using System.Diagnostics;

public class Ananlyzer
{
    public Func<long, long> Program;
    public long Min = 0;
    public long Max = 0;

    private static readonly long GlobalMin = long.MinValue/2;
    private static readonly long GlobalMax = long.MaxValue/2;
    private static readonly long SearchValue = 2026;

    private static readonly long SearchStep = 1000000;
    private static readonly long SlopeMaxLength = 10000000000000;

    public void FindPositions()
    {
        FindRange();
        var position = Min;
        var stopwatch = Stopwatch.StartNew();

        List<Equation> Equations = [];
        while(position <= Max)
        {
            if (stopwatch.Elapsed >= TimeSpan.FromSeconds(30))
            {
                var percentage = (position - Min) * 100.0d/(Max-Min);
                Console.WriteLine($"Position at {percentage:0.######}% of range so far");
                stopwatch.Restart();
            }

            var a1 = Program(position);
            if(a1 == SearchValue)
            {
                position += SearchStep;
                continue;
            }

            var a2 = Program(position+1);
            var m = a2-a1;
            var c = a1 - m*position;
            Func<long,long> equation = x => x*m + c;

            var max = FindMax(equation, position+1, position+SlopeMaxLength);
            var min = FindMin(equation, position-SlopeMaxLength, position+1);
            Equations.Add(new Equation
            {
                M = m,
                C = c,
                Min = min,
                Max = max
            });
            
            position = max + 1;;
        }
        var MaxPositions = Max-Min+1;
        var nonFlat = Equations.Sum(x => x.Max-x.Min+1);
        var searchPositions = MaxPositions - nonFlat;

        Console.WriteLine($"Maximum points in estimated range: {MaxPositions}");
        Console.WriteLine($"Found {Equations.Count} equations outside the {SearchValue} flat");
        Console.WriteLine($"Points on found equations: {nonFlat}");
        Console.WriteLine($"Points with {SearchValue}: {searchPositions}");
    }

    public void FindRange()
    {
        var a1 = Program(GlobalMin);
        var a2 = Program(GlobalMin+1);
        var m = a2-a1;
        var c = a1 - m*GlobalMin;
        Func<long,long> equation = x => x*m + c;

        var min = FindMax(equation, GlobalMin, GlobalMax);
        Min = min + 1;

        a1 = Program(GlobalMax-1);
        a2 = Program(GlobalMax);
        m = a2-a1;
        c = a2 - m*GlobalMax;
        equation = x => x*m + c;

        var max = FindMin(equation, Min, GlobalMax);
        Max = max - 1;

        Console.WriteLine($"Min, Max: {Min}, {Max}");
        Console.WriteLine($"Possiblee values in range: {Max-Min+1}");
    }

    private long FindMax(Func<long,long> equation, long min, long max)
    {
        var midpoint = Midpoint(min,max);
        while(midpoint != min)
        {
            if(Program(midpoint) != equation(midpoint))
                max = midpoint;
            else
                min = midpoint;
            midpoint = Midpoint(min,max);
        }
        return Program(max) == equation(max) ? max : max-1;
    }
    private long FindMin(Func<long,long> equation, long min, long max)
    {
        var midpoint = Midpoint(min,max);
        while(midpoint != min)
        {
            if(Program(midpoint) != equation(midpoint))
                min = midpoint;
            else
                max = midpoint;
            midpoint = Midpoint(min,max);
        }
        return Program(min) == equation(min) ? min : min+1;
    }

    private static long Midpoint(long a, long b) =>
        (a & b) + ((a ^ b) >> 1);
    public void BuildProgram()
    {
        var lines = File.ReadAllLines("input.txt");
        List<Func<long,long>> steps = [];
        foreach(var line in lines)
        {
            var words = line.Split(" ");
            var accFirst = words[2] == "acc";
            var value = long.Parse(words[accFirst ? 4 : 2]);
            
            if(words.Length > 5)
            {
                var lessThan = words[7] == "<";
                var condition = long.Parse(words[8]);

                steps.Add((accFirst, lessThan) switch
                {
                    (true, true)    => x => x < condition ? x + value : x,
                    (true, false)   => x => x > condition ? x + value : x,
                    (false, true)   => x => x < condition ? value - x : x,
                    (false, false)  => x => x > condition ? value - x : x
                });
            }
            else
            {
                steps.Add(accFirst switch
                {
                    true    => x => x + value,
                    false   => x => value - x
                });
            }
        }

        long program(long x)
        {
            var acc = x;
            foreach (var step in steps)
                acc = step(acc);
            return acc;
        }
        Program = program;
    }
}

public class Equation
{
    public long M;
    public long C;
    public long Min;
    public long Max;
}