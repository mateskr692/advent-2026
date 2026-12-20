public class Board
{
    char[][] Grid;
    bool IsInvalid = false;
    
    int Size => Grid[0].Length;
    bool IsFull => !Grid.Any(x => x.Contains('.'));

    public void Set((int y, int x) position, char value)
    {
        Grid[position.y][position.x] = value;
        if(!IsFull && IsLoop(position))
            IsInvalid = true;
    }

    public Board Repair()
    {
        Deduce();
        if(IsInvalid || IsFull)
            return this;
        
        (int y, int x) = FirstOccurance('.');
        var possible = PossibleConnections(y, x);
        foreach(var p in possible)
        {
            var copy = new Board
            {
                Grid = [.. Grid.Select(x => (char[])x.Clone())],
                IsInvalid = false
            };
            copy.Set((y,x), p);
            if(copy.IsInvalid)
                continue;

            copy = copy.Repair();
            if(copy.IsFull && !copy.IsInvalid && copy.IsFullLoop())
                return copy;
        }
        return this;
    }

    public void Deduce()
    {
        int deduced;
        do
        {
            deduced = 0;
            for(int y = 0; y < Size; y++)
                for(int x = 0; x < Size; x++)
                {
                    if(Grid[y][x] != '.')
                        continue;

                    var req = RequeiredConnection(y,x);
                    if(req.Length > 1)
                    {
                        IsInvalid = true;
                        return;
                    }
                    if(req.Length == 1)
                    {
                        Set((y,x), req[0]);
                        if(IsInvalid) return;

                        deduced++;
                        continue;
                    }

                    var possible = PossibleConnections(y,x);
                    if(possible.Length == 1)
                    {
                        Set((y,x), possible[0]);
                        if(IsInvalid) return;

                        deduced++;
                    }
                }
            // Console.WriteLine($"Deducded: {deduced} connections");
        } while(deduced > 0);
    }

    private (int y, int x) FirstOccurance(char c)
    {
        for (int row = 0; row < Grid.Length; row++)
        {
            int column = Array.IndexOf(Grid[row], c);
            if (column >= 0)
                return (row, column);
        }
        return (-1, -1);
    }

    private char[] RequeiredConnection(int y, int x)
    {
        bool up = y > 0 && Grid[y-1][x] is '|' or '7' or 'F';
        bool left = x > 0 && Grid[y][x-1] is '-' or 'L' or 'F';
        bool right = x < Size-1 && Grid[y][x+1] is '-' or '7' or 'J';
        bool down = y < Size-1 && Grid[y+1][x] is '|' or 'L' or 'J';

        var open = (up?1:0) + (down?1:0) + (left?1:0) + (right?1:0);
        int i = 0, possibleCount = open * (open-1) / 2;

        var possible = new char[possibleCount];
        if(up && left) possible[i++] = 'J';
        if(up && right) possible[i++] = 'L';
        if(up && down) possible[i++] = '|';
        if(left && right) possible[i++] = '-';
        if(left && down) possible[i++] = '7';
        if(right && down) possible[i++] = 'F';
        
        return possible;
    }

    private char[] PossibleConnections(int y, int x)
    {
        bool upRequired = y > 0 && Grid[y-1][x] is '|' or '7' or 'F';
        bool leftRequired = x > 0 && Grid[y][x-1] is '-' or 'L' or 'F';
        bool rightRequired = x < Size-1 && Grid[y][x+1] is '-' or '7' or 'J';
        bool downRequired = y < Size-1 && Grid[y+1][x] is '|' or 'L' or 'J';

        bool up = upRequired || (y > 0 && Grid[y-1][x] is '.');
        bool left = leftRequired || (x > 0 && Grid[y][x-1] is '.');
        bool right = rightRequired || (x < Size-1 && Grid[y][x+1] is '.');
        bool down = downRequired || (y < Size-1 && Grid[y+1][x] is '.');

        Span<char> possible = stackalloc char[6];
        int i = 0;

        if(up && left && !rightRequired && !downRequired) possible[i++] = 'J';
        if(up && right && !leftRequired && !downRequired) possible[i++] = 'L';
        if(up && down && !leftRequired && !rightRequired) possible[i++] = '|';
        if(left && right && !upRequired && !downRequired) possible[i++] = '-';
        if(left && down && !upRequired && !rightRequired) possible[i++] = '7';
        if(right && down && !upRequired && !leftRequired) possible[i++] = 'F';
        
        return possible[..i].ToArray();
    }

    private bool IsFullLoop()
    {
        var obsttacles = Grid.Sum(x => x.Count('#'));
        var start = FirstOccurance('F');
        
        var visited = 0;
        var position = start;
        var direction = 'U';    //U, R, D, L
        do
        {
            (position, direction) = (Grid[position.y][position.x], direction) switch
            {
                ('F', 'U') or ('L', 'D') or ('-', 'R') => ((y: position.y, x: position.x+1), 'R'),
                ('7', 'U') or ('J', 'D') or ('-', 'L') => ((y: position.y, x: position.x-1), 'L'),
                ('7', 'R') or ('F', 'L') or ('|', 'D') => ((y: position.y+1, x: position.x), 'D'),
                ('L', 'L') or ('J', 'R') or ('|', 'U') => ((y: position.y-1, x: position.x), 'U'),
                (_, _) => throw new Exception()
            };
            visited++;

        } while(position.x != start.x || position.y != start.y);

        return visited + obsttacles == Size*Size;
    }

    private bool IsLoop((int y, int x) start)
    {
        var visited = 0;
        var position = start;
        var direction = Grid[position.y][position.x] switch
        {
            'F' or 'L' or '-' => 'L',
            '7' or 'J' => 'R',
            '|' => 'D'
        };
        do
        {
            (position, direction) = (Grid[position.y][position.x], direction) switch
            {
                ('F', 'U') or ('L', 'D') or ('-', 'R') => ((y: position.y, x: position.x+1), 'R'),
                ('7', 'U') or ('J', 'D') or ('-', 'L') => ((y: position.y, x: position.x-1), 'L'),
                ('7', 'R') or ('F', 'L') or ('|', 'D') => ((y: position.y+1, x: position.x), 'D'),
                ('L', 'L') or ('J', 'R') or ('|', 'U') => ((y: position.y-1, x: position.x), 'U'),
                ('.', _) => ((0,0), 'X')
            };
            visited++;
            if(direction == 'X')
                return false;

        } while(position.x != start.x || position.y != start.y);
        return true;
    }

    public ulong PrintTime()
    {
        ulong time = 0;
        for(int y = 0; y < Size; y++)
            for(int x = 0; x < Size; x++)
                time += (ulong)(1+y+1000*x) * PrintTimes[Grid[y][x]];

        return time;
    }

    private readonly static Dictionary<char, ulong> PrintTimes = new()
    {
        {'|', 2},
        {'-', 3},
        {'F', 5},
        {'7', 7},
        {'L', 11},
        {'J', 13},
        {'#', 0},
        {'.', 0},
    };

    public void WriteLines()
    {
        foreach(var line in Grid)
            Console.WriteLine(line);
    }
    public static Board Load(string path)
    {
        var board = new Board();
        var lines = File.ReadAllLines(path);
        board.Grid = [.. lines.Select(x => x.ToCharArray())];
        return board;
    }
}