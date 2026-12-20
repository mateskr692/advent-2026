public class MundaneMap
{
    public char Name;
    public char[][] Grid;
    public HashSet<Direction> OpenSpots = [];
    public Dictionary<(Direction start, Direction end), long> OpenPaths = [];

    public void FindAllPaths()
    {
        List<Position> positions = 
        [
            new(){Dir = Direction.Up,    Y = 0,               X = Room.RoomSize/2},
            new(){Dir = Direction.Down,  Y = Room.RoomSize-1, X = Room.RoomSize/2},
            new(){Dir = Direction.Left,  Y = Room.RoomSize/2, X = 0},
            new(){Dir = Direction.Right, Y = Room.RoomSize/2, X = Room.RoomSize-1}
        ];

        for(int a = 0; a < positions.Count; a++)
            for(int b = a+1; b < positions.Count; b++)
            {
                var start = positions[a];
                var end = positions[b];
                
                var path = FindPath(start, end);
                if(path is null)
                    continue;

                OpenSpots.Add(start.Dir);
                OpenSpots.Add(end.Dir);
                OpenPaths[(start.Dir, end.Dir)] = path.Count-1;
                OpenPaths[(end.Dir, start.Dir)] = path.Count-1;
            }
    }

    public List<Position> FindPath(Position start, Position end)
    {
        end = new Position{ Y = end.Y, X = end.X};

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

    private List<Position> GetNeighbours(Position p)
    {
        var neighbours = new List<Position>();
        if(p.X-1 >= 0 && Grid[p.Y][p.X-1] == '.')
            neighbours.Add(new Position{Y = p.Y, X = p.X-1});
        if(p.X+1 < Room.RoomSize && Grid[p.Y][p.X+1] == '.')
            neighbours.Add(new Position{Y = p.Y, X = p.X+1});
        if(p.Y-1 >= 0 && Grid[p.Y-1][p.X] == '.')
            neighbours.Add(new Position{Y = p.Y-1, X = p.X});
        if(p.Y+1 < Room.RoomSize && Grid[p.Y+1][p.X] == '.')
            neighbours.Add(new Position{Y = p.Y+1, X = p.X});

        return neighbours;
    }

    private static int HeurisiticCost(Position start, Position end)
    {
        var distance = Math.Abs(end.Y - start.Y) + Math.Abs(end.X - start.X);
        return distance;
    }

}
