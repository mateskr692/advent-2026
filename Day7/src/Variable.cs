public class Variable
{
    public string Name;
    public int Index;
    public Point? Value = null;
    public List<Equation> RelatedEquations = [];

    public static Dictionary<string, Variable> All = [];
    public static Variable Get(string name)
    {
        return All.TryGetValue(name, out var existing) 
            ? existing 
            : All[name] = new Variable { Name = name, Index = All.Count };
    }
}

public class Equation
{
    public Point Value;
    public List<(string Name, int Coefficient)> Variables = [];

    public static List<Equation> All = [];
    public static Equation New()
    {
        var equation = new Equation();
        All.Add(equation);
        return equation;
    }
}