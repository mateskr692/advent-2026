
public record struct Point(int Y, int X);
public class Maze
{
    char[][] Grid;
    int Width;
    int Height;

    public Maze(List<string> data)
    {
        Height = data.Count;
        Width = data[0].Length;
        Grid =  [.. data.Select(x => x.ToCharArray())];
    }

    public int GetFewestInstructionsInSequance()
    {
        var totalMoves = 0;
        var robots = FindPositions('@');
        var shelters = FindPositions('S');
        for(int i = 0; i < robots.Count; i++)
        {
            var path = FindPath(new PointList([robots[i]]), new PointList([shelters[i]]));
            totalMoves += path.Count-1;
        }
        return totalMoves;
    }

    public int GetFewestInstructionsInBroadcast()
    {
        var robots = new PointList(FindPositions('@'));
        var shelters = new PointList(FindPositions('S'));

        var path = FindPath(robots, shelters);
        return path.Count-1;
    }

    private List<Point> FindPositions(char c)
    {
        var positions = new List<Point>();
        for(int y = 0; y < Height; y++)
            for(int x = 0; x < Width; x++)
                if(Grid[y][x] == c)
                    positions.Add(new Point(y,x));
        
        return positions;
    }

    public List<PointList> FindPath(PointList start, PointList end)
    {
        Dictionary<PointList, PointList> cameFrom = [];
        Dictionary<PointList, int> gScore = [];
        gScore[start] = 0;

        Dictionary<PointList, int> fScore = [];
        fScore[start] = HeurisiticCost(start, end);

        var openSet = new PriorityQueue<PointList, int>();
        openSet.Enqueue(start, fScore[start]);

        while(openSet.TryDequeue(out var current, out var queuedFScore))
        {
             if (!fScore.TryGetValue(current, out var currentFScore) || queuedFScore != currentFScore)
                continue;

            if(current == end)
                return ReconstructPath(cameFrom, current);
            
            foreach(var neighbour in GetNeighbours(current))
            {
                var tenativeGScore = gScore.GetOrMax(current) + 1;
                if(tenativeGScore < gScore.GetOrMax(neighbour))
                {
                    cameFrom[neighbour] = current;
                    gScore[neighbour] = tenativeGScore;
                    fScore[neighbour] = tenativeGScore + HeurisiticCost(neighbour, end);
                    openSet.Enqueue(neighbour, fScore[neighbour]);
                }
            }
        }
        return null;
    }

    private List<PointList> GetNeighbours(PointList current)
    {
        var neighbours = new List<PointList>();
        Point[] left = new Point[current.Count];
        Point[] right = new Point[current.Count];
        Point[] up = new Point[current.Count];
        Point[] down = new Point[current.Count];
        
        for(int i = 0; i < current.Count; i++)
        {
            var p = current[i];
            left[i] = new Point(p.Y, Grid[p.Y][p.X-1] == '#' ? p.X : p.X-1);
            right[i] = new Point(p.Y, Grid[p.Y][p.X+1] == '#' ? p.X : p.X+1);
            up[i] = new Point(Grid[p.Y-1][p.X] == '#' ? p.Y : p.Y-1, p.X);
            down[i] = new Point(Grid[p.Y+1][p.X] == '#' ? p.Y : p.Y+1, p.X);
        }

        if (!left.SequenceEqual(current))
            neighbours.Add(new PointList(left));
        if (!right.SequenceEqual(current))
            neighbours.Add(new PointList(right));
        if (!up.SequenceEqual(current))
            neighbours.Add(new PointList(up));
        if (!down.SequenceEqual(current))
            neighbours.Add(new PointList(down));

        return neighbours;
    }

    private List<PointList> ReconstructPath(Dictionary<PointList, PointList> cameFrom, PointList current)
    {
        List<PointList> totalPath = [current];
        while(cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            totalPath.Add(current);
        }
        totalPath.Reverse();
        PrintPath(totalPath);
        return totalPath;
    }

    private void PrintPath(List<PointList> path)
    {
        var previous = path[0];
        var directions = "";
        foreach(var current in path[1..])
        {
            char? dir = null;
            for(int i = 0; i < current.Count; i++)
            {
                if(current[i].X == previous[i].X+1)
                    dir = 'R';
                else if(current[i].X == previous[i].X-1)
                    dir = 'L';
                else if(current[i].Y == previous[i].Y+1)
                    dir = 'D';
                else if(current[i].Y == previous[i].Y-1)
                    dir = 'U';

                if(dir is not null)
                    break;
            }
            directions += dir;
            previous = current;
        }
        Console.WriteLine($"Path found: {directions}");
    }

    private static int HeurisiticCost(PointList start, PointList end)
    {
        var cost = 0;
        for(int i = 0; i < start.Count; i++)
        {
            var p1 = start[i];
            var p2 = end[i];
            var distance = Math.Abs(p2.Y - p1.Y) + Math.Abs(p2.X - p1.X);
            cost = Math.Max(cost, distance);
        }
        return cost;
    }

    public static List<Maze> All = [];
    public static void Load(string path)
    {
        var lines = File.ReadAllLines(path);
        List<List<string>> groups = [[]];

        foreach (var line in lines)
        {
            if (string.IsNullOrEmpty(line))
            {
                groups.Add([]);
                continue;
            }
            groups[^1].Add(line);
        }

        foreach(var group in groups)
            All.Add(new Maze(group));
    }
}

public static class DictExtension
{
    extension(Dictionary<PointList,int> dict)
    {
        public int GetOrMax(PointList p)
        {
            if (dict.TryGetValue(p, out var value))
                return value;
            return dict[p] = int.MaxValue;
        }
    }
}