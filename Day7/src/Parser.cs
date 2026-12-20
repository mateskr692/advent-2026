public static class Parser
{
    public static void ParseText()
    {
        var lines = File.ReadAllLines("instructions.txt");
        foreach(var line in lines)
        {
            var equation = Equation.New();
            var words = line.Split(" ");
            if (words.Contains("at"))
            {
                //A is at x,y
                //A = x,y
                var A = Variable.Get(words[0]);
                A.RelatedEquations.Add(equation);

                equation.Value = Point.Parse(words[3]);
                equation.Variables = 
                [
                    (A.Name, 1)
                ];
            }
            else if(words.Contains("from"))
            {
                //A is x,y from B
                //A - B = x,y
                var A = Variable.Get(words[0]);
                var B = Variable.Get(words[4]);
                A.RelatedEquations.Add(equation);
                B.RelatedEquations.Add(equation);
                
                equation.Value = Point.Parse(words[2]);
                equation.Variables = 
                [
                    (A.Name, 1), 
                    (B.Name, -1)
                ];
            }
            else
            {
                //A is between C and D
                //C + D - 2A = 0,0
                var A = Variable.Get(words[0]);
                var B = Variable.Get(words[3]);
                var C = Variable.Get(words[5]);
                A.RelatedEquations.Add(equation);
                B.RelatedEquations.Add(equation);
                C.RelatedEquations.Add(equation);

                equation.Value = new Point(0,0);
                equation.Variables = 
                [
                    (A.Name, -2), 
                    (B.Name, 1), 
                    (C.Name, 1)
                ];
            }
        }
        Console.WriteLine($"Variables count: {Variable.All.Count}");
        Console.WriteLine($"Equations count: {lines.Length}");
    }
}