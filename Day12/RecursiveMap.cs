public class RecursiveMap
{
    public char Name;
    public char[][] Grid;
    public HashSet<Direction> OpenSpots = [];
    public Dictionary<(Direction start, Direction end), long> OpenPaths = [];
    
    public void FindAllPaths()
    {
        List<Position> positions = [];
        for(int i = 0; i <  Room.RoomSize; i++)
        {
            positions.Add(new() {Dir = Direction.Up,   Y = 0, X = i});
            positions.Add(new() {Dir = Direction.Down, Y = Room.RoomSize-1, X = i});
            positions.Add(new() {Dir = Direction.Left, Y = i, X = 0});
            positions.Add(new() {Dir = Direction.Right, Y = i, X = Room.RoomSize-1});
        }

        for(int a = 0; a < positions.Count; a++)
            for(int b = a+1; b < positions.Count; b++)
            {
                var start = positions[a];
                var end = positions[b];

                var path = FindPath(start, end);
                if(path is null)
                    continue;

                var pathCost = GetPathCost(path);
                OpenSpots.Add(start.Dir);
                OpenSpots.Add(end.Dir);

                if(OpenPaths.ContainsKey((start.Dir, end.Dir)))
                {
                    throw new Exception($"Room {Name}, already contains path {start.Dir}->{end.Dir}");
                }
                OpenPaths[(start.Dir, end.Dir)] = pathCost;
                OpenPaths[(end.Dir, start.Dir)] = pathCost;
            }
    }

    public List<Position> FindPath(Position start, Position end)
    {
        Dictionary<Position, Position> cameFrom = [];
        Dictionary<Position, long> gScore = [];
        gScore[start] = 0;

        Dictionary<Position, long> fScore = [];
        fScore[start] = HeurisiticCost(start, end);

        var openSet = new PriorityQueue<Position, long>();
        openSet.Enqueue(start, fScore[start]);

        while(openSet.TryDequeue(out var current, out var queuedFScore))
        {
             if (!fScore.TryGetValue(current, out var currentFScore) || queuedFScore != currentFScore)
                continue;

            if(current == end)
                return ReconstructPath(cameFrom, current);
            
            foreach(var (neighbour, cost) in GetNeighbours(current))
            {
                var tenativeGScore = gScore.GetOrMax(current) + cost;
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
    private List<Position> ReconstructPath(Dictionary<Position, Position> cameFrom, Position current)
    {
        List<Position> totalPath = [current];
        while(cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            totalPath.Add(current);
        }
        totalPath.Reverse();
        return totalPath;
    }

    private long GetPathCost(List<Position> path)
    {
        long cost = 0;
        var previous = path[0];
        foreach(var point in path[1..])
        {
            if((point.Y, point.X) != (previous.Y, previous.X))
                cost += 1;
            else
            {
                var mundane = Room.All[Grid[point.Y][point.X]].Mundane;
                cost += mundane.OpenPaths[new() {start = previous.Dir, end = point.Dir}];
            }
            previous = point;
        }
        return cost;
    }

    private List<(Position position, long cost)> GetNeighbours(Position p)
    {
        var neighbours = new List<(Position position, long cost)>();
        var mundane = Room.All[Grid[p.Y][p.X]].Mundane;

        //left
        if(p.Dir != Direction.Left)
        {
            if(mundane.OpenPaths.TryGetValue((p.Dir, Direction.Left), out var costLeft))
                neighbours.Add(new()
                {
                    position = new(){ Dir = Direction.Left, Y = p.Y, X = p.X },
                    cost = costLeft
                });
        }
        else if(p.X-1 >= 0)
        {
            neighbours.Add(new()
            {
                position = new(){ Dir = Direction.Right, Y = p.Y, X = p.X-1 },
                cost = 1
            });
        } 

        //right
        if(p.Dir != Direction.Right)
        {
            if(mundane.OpenPaths.TryGetValue((p.Dir, Direction.Right), out var costRight))
                neighbours.Add(new()
                {
                    position = new(){ Dir = Direction.Right, Y = p.Y, X = p.X },
                    cost = costRight
                });
        }
        else if(p.X+1 < Room.RoomSize)
        {
            neighbours.Add(new()
            {
                position = new(){ Dir = Direction.Left, Y = p.Y, X = p.X+1 },
                cost = 1
            });
        } 

        //up
        if(p.Dir != Direction.Up)
        {
            if(mundane.OpenPaths.TryGetValue((p.Dir, Direction.Up), out var costUp))
                neighbours.Add(new()
                {
                    position = new(){ Dir = Direction.Up, Y = p.Y, X = p.X },
                    cost = costUp
                });
        }
        else if(p.Y-1 >= 0)
        {
            neighbours.Add(new()
            {
                position = new(){ Dir = Direction.Down, Y = p.Y-1, X = p.X },
                cost = 1
            });
        }

        //down
        if(p.Dir != Direction.Down)
        {
            if(mundane.OpenPaths.TryGetValue((p.Dir, Direction.Down), out var costDown))
                neighbours.Add(new()
                {
                    position = new(){ Dir = Direction.Down, Y = p.Y, X = p.X },
                    cost = costDown
                });
        }
        else if(p.Y+1 < Room.RoomSize)
        {
            neighbours.Add(new()
            {
                position = new(){ Dir = Direction.Up, Y = p.Y+1, X = p.X },
                cost = 1
            });
        } 

        return neighbours;
    }

    private static int HeurisiticCost(Position start, Position end)
    {
        var distance = Math.Abs(end.Y - start.Y) + Math.Abs(end.X - start.X);
        return distance;
    }
}