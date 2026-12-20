public static class Visitor
{
    public static HashSet<Variable> Variables = [];
    public static HashSet<Equation> Equations = [];

    public static void Clear()
    {
        Variables = [];
        Equations = [];
    }
    public static void Visit(string name)
    {
        var variable = Variable.Get(name);
        if(Variables.Contains(variable))
            return;

        Variables.Add(variable);
        foreach(var equation in variable.RelatedEquations)
        {
            if(Equations.Contains(equation))
                continue;
            
            Equations.Add(equation);
            foreach(var related in equation.Variables)
                Visit(related.Name);
        }
    }

    public static void VariableStats()
    {
        foreach(var v in Variable.All.Values)
        {
            Visit(v.Name);
            Console.WriteLine($"{v.Name}:\t\tvariables = {Variables.Count},\tequations = {Equations.Count}");
            Clear();
        }
    }
}