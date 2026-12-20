public static class NaiveScanner
{
    public static void Scan()
    {
        var lines = File.ReadAllLines("input.txt");
        long acc = 2026;
        foreach(var line in lines)
        {
            var words = line.Split(" ");
            if(words.Length > 5)
            {
                var lessThan = words[7] == "<";
                var condition = long.Parse(words[8]);
                var shouldRun = lessThan
                    ? acc < condition
                    : acc > condition;
                if(!shouldRun)
                    continue;
            }
            var accFirst = words[2] == "acc";
            var value = long.Parse(words[accFirst ? 4 : 2]);
            
            acc = accFirst 
                ? acc + value 
                : value - acc;
        }

        Console.WriteLine($"ACC: {acc}");
    }

    public static void ScanBackwards(long searchValue = 2026)
    {
        var lines = File.ReadAllLines("input.txt");
        HashSet<long> possibleAcc = [searchValue];
        HashSet<long> previousAcc = [];

        foreach(var line in lines.Reverse())
        {
            Console.WriteLine($"Checking line {lines.IndexOf(line)}");
            Console.WriteLine($"Count of possible ACC: {possibleAcc.Count}");

            var words = line.Split(" ");
            
            var accFirst = words[2] == "acc";
            var value = long.Parse(words[accFirst ? 4 : 2]);
            previousAcc.Clear();
            
            if(words.Length == 5)
            {
                foreach(var acc in possibleAcc)
                    previousAcc.Add(accFirst ? acc - value : value - acc);
                
                (possibleAcc, previousAcc) = (previousAcc, possibleAcc);
                continue;
            }

            var lessThan = words[7] == "<";
            var condition = long.Parse(words[8]);
            foreach(var acc in possibleAcc)
            {
                var oldAcc = accFirst ? acc - value : value - acc;
                if(lessThan? (oldAcc < condition) : (oldAcc > condition))
                    previousAcc.Add(oldAcc);
                if(lessThan? !(acc < condition) : !(acc > condition))
                    previousAcc.Add(acc);
            }
            (possibleAcc, previousAcc) = (previousAcc, possibleAcc);
        }

        var startAcc = possibleAcc.OrderBy(x => x);
        // Console.WriteLine(string.Join(", ", startAcc));
        Console.WriteLine($"Count of possible ACC: {startAcc.Count()}");
    }
}