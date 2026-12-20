var real1 = (X: 47, Y: 30);
var real2 = (X: 29, Y: 59);
var real3 = (X: 56, Y: 35);

BuildGraph();
Untangle();
Transform();

Console.WriteLine($"Node 1: {Node.GetNode(1).X},{Node.GetNode(1).Y}");
Console.WriteLine($"Node 2: {Node.GetNode(2).X},{Node.GetNode(2).Y}");
Console.WriteLine($"Node 3: {Node.GetNode(3).X},{Node.GetNode(3).Y}");
Console.WriteLine($"Node 2026: {Node.GetNode(2026).X},{Node.GetNode(2026).Y}");


void BuildGraph()
{
    var lines = File.ReadAllLines("nodes.txt");
    Dictionary<int, Node> nodes = [];
    
    foreach(var line in lines)
    {
        var split = line.Split('-');
        var (id, connections) = (int.Parse(split[0]), split[1].Split(',').Select(x => int.Parse(x)));
    
        var node = Node.GetNode(id);
        foreach(var connectedId in connections)
        {
            var node2 = Node.GetNode(connectedId);
            if(!node.Connected.Contains(node2))
                node.Connected.Add(node2);
            if(!node2.Connected.Contains(node))
                node2.Connected.Add(node);
        }
    }
}

void Untangle()
{
    var middlePosition = (Node.All.Count-1)/2;
    Node middleNode = null;

    //start at any corner
    var current = Node.All.First(x => x.Value.Connected.Count == 2).Value;
    for(int i = 0; current is not null; i++)
    {
        current.SetPosition(i);
        if(current.Position == middlePosition)
            middleNode = current;

        current = current.Next();
    }

    Console.WriteLine($"Grid size: {Node.GridSize}x{Node.GridSize}");
    Console.WriteLine($"Middle node: {middleNode.Id}");
}

void Transform()
{
    for(int i = 0; i < 8; i++)
    {
        Shift();
        if(VerifyPosition())
            return;

        Rotate();
        if(i == 3)
            Flip();
    }
}

void Rotate()
{
    foreach(var node in Node.All.Values)
        (node.X, node.Y) = (node.Y, Node.GridSize-1-node.X);
}

void Flip()
{
    foreach(var node in Node.All.Values)
        (node.X, node.Y) = (node.X, Node.GridSize-1-node.Y);
}

void Shift()
{
    var node1 = Node.GetNode(1);
    var shift = (X: real1.X - node1.X, Y: real1.Y - node1.Y);

    foreach(var node in Node.All.Values)
        (node.X, node.Y) = (node.X + shift.X, node.Y + shift.Y);
}

bool VerifyPosition()
{
    if(Node.GetNode(1).X == real1.X && Node.GetNode(1).Y == real1.Y &&
       Node.GetNode(2).X == real2.X && Node.GetNode(2).Y == real2.Y &&
       Node.GetNode(3).X == real3.X && Node.GetNode(3).Y == real3.Y)
       return true;
    
    return false;
}

public class Node
{
    public required int Id {get; set;}
    public int? Position {get; set;}
    public int? X {get; set;}
    public int? Y {get; set;}
    public List<Node> Connected {get; set;} = [];

    public void SetPosition(int pos)
    {
        Position = pos;
        Y = pos / GridSize;
        if(Y % 2 == 0)
            X = pos % GridSize;
        else
            X = GridSize-1 - (pos % GridSize);
    }

    public int UnknownCount() => Connected.Count(x => x.Position is null);
    public int KnownCount() => Connected.Count(x => x.Position is not null);
    public Node? Next()
    {
        var unknown = Connected.Where(x => x.Position is null);
        if (!unknown.Any())
            return null;
            
        return unknown
            .Select(node => (node, known: node.KnownCount(), unknown: node.UnknownCount()))
            .OrderByDescending(x => x.known)
            .ThenBy(x => x.unknown)
            .First().node;
    }

    public static Dictionary<int, Node> All = [];
    public static Node GetNode(int id)
    {
        return All.TryGetValue(id, out var existing)
            ? existing
            : All[id] = new Node { Id = id };
    }
    public static int GridSize => (int)Math.Sqrt(All.Count);
}