public class Room
{
    public char Name;
    public MundaneMap Mundane;
    public RecursiveMap Recursive;


    public static int RoomSize;
    public static Dictionary<char, Room> All = [];    

    public static void LoadRooms()
    {
        var lines = File.ReadAllLines("input.txt");
        RoomSize = lines[2].Length;
        for(int i = 0; i < lines.Length; i += RoomSize*2 + 5)
        {
            var room = new Room
            {
                Name = lines[i][6],
                Recursive = new RecursiveMap
                {
                    Grid =  [.. lines[(i+2)..(i+2 + RoomSize)].Select(x => x.ToCharArray())],
                    Name = lines[i][6]
                },
                Mundane = new MundaneMap
                {
                    Grid =  [.. lines[(i+3+RoomSize)..(i+3+RoomSize + RoomSize)].Select(x => x.ToCharArray())],
                    Name = lines[i][6]
                }
            };
            All[room.Name] = room;
        }
    }

    public static void CalculateMundaneRooms()
    {
        foreach(var room in All.Values)
        {
            room.Mundane.FindAllPaths();

            var spots = room.Mundane.OpenSpots.Select(x => $"{x}");
            var paths = room.Mundane.OpenPaths.Select(x => $"{x.Key.start}->{x.Key.end}: {x.Value}");
            Console.WriteLine($"Room {room.Name} Mundane stats:");
            Console.WriteLine($"Open spots: {string.Join(", ", spots)}");
            Console.WriteLine($"Open paths: {string.Join(", ", paths)}");
        }
        Console.WriteLine();
    }

    public static void CalculateRecursiveRooms(int recursionLevel = 0)
    {
        CalculateMundaneRooms();

        for(int level = 0; level <= recursionLevel; level++)
        {
            foreach(var room in All.Values)
            {
                room.Recursive.FindAllPaths();

                var spots = room.Recursive.OpenSpots.Select(x => $"{x}");
                var paths = room.Recursive.OpenPaths.Select(x => $"{x.Key.start}->{x.Key.end}: {x.Value}");
                Console.WriteLine($"Room {room.Name} Recursion {level} stats:");
                Console.WriteLine($"Open spots: {string.Join(", ", spots)}");
                Console.WriteLine($"Open paths: {string.Join(", ", paths)}");
            }
            Console.WriteLine();

            foreach(var room in All.Values)
            {
                room.Mundane.OpenPaths = room.Recursive.OpenPaths;
                room.Mundane.OpenSpots = room.Recursive.OpenSpots;
                room.Recursive.OpenPaths = [];
                room.Recursive.OpenSpots = [];
            }
        }
    }
}

public enum Direction
{
    Left, Right, Up, Down
}
public record struct Position
{
    public int Y;
    public int X;
    public Direction Dir;

    public override readonly string ToString() => $"({Y},{X})";
}

public static class DictExtension
{
    extension(Dictionary<Position,long> dict)
    {
        public long GetOrMax(Position p)
        {
            if (dict.TryGetValue(p, out var value))
                return value;
            return dict[p] = long.MaxValue;
        }
    }
}