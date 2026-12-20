using System.Globalization;

public class Matrix
{
    public decimal[][] Coefficients;
    public Point[] Values;
    
    public void Reduce()
    {
        for(int y = 0, x = 0; y < Coefficients.Length && x < Coefficients[0].Length;)
        {
            var yMax = BestPivotIndex(y,x);
            if(Coefficients[yMax][x] == 0)
            {
                x++;
                continue;
            }

            SwapLines(y, yMax);
            ScaleColumns(y, x);
            y++;
            x++;
        }

        var factor = Coefficients[^1][^1];
        for(int x = 0; x < Coefficients[0].Length; x++)
            Coefficients[^1][x] = Coefficients[^1][x] / factor;
        Values[^1] = Values[^1] / factor;
    }

    public void SwapVariableToLastColumn(string variable)
    {
        var index = Variable.Get(variable).Index;
        var lastIndex = Coefficients[0].Length-1;
        for(int y = 0; y < Coefficients.Length; y++)
            (Coefficients[y][index], Coefficients[y][lastIndex]) = (Coefficients[y][lastIndex], Coefficients[y][index]);
    }

    private int BestPivotIndex(int y, int x)
    {
        int bestIndex = y;
        for(int i = y; i < Coefficients.Length; i++)
        {
            if(Math.Abs(Coefficients[i][x]) > Math.Abs(Coefficients[bestIndex][x]))
                bestIndex = i;
        }
        return bestIndex;
    }

    private void ScaleColumns(int y, int x)
    {
        for(int i = y+1; i < Coefficients.Length; i++)
        {
            var factor = Coefficients[i][x] / -Coefficients[y][x];

            Values[i] = Values[i] + (Values[y] * factor);
            for(int j = 0; j < Coefficients[0].Length; j++)
                Coefficients[i][j] += factor * Coefficients[y][j];
        }
    }

    private void SwapLines(int y1, int y2)
    {
        (Coefficients[y1], Coefficients[y2]) = (Coefficients[y2], Coefficients[y1]);
        (Values[y1], Values[y2]) = (Values[y2], Values[y1]);
    }

    public void Save(string path)
    {
        using var writer = new StreamWriter(path, append: false);
        for(int y = 0; y < Coefficients.Length; y++)
        {
            for(int x = 0; x < Coefficients[y].Length; x++)
            {
                string fromated = Coefficients[y][x].ToString("0.############################", CultureInfo.InvariantCulture);
                writer.Write($"{fromated}\t");
            }
            var (a, b) = Values[y];
            var aFormated = a.ToString("0.############################", CultureInfo.InvariantCulture);
            var bFormatted = b.ToString("0.############################", CultureInfo.InvariantCulture);
            writer.Write($"({aFormated},{bFormatted})\n");
        }
    }
    public static Matrix Build()
    {
        var columns = Variable.All.Count;
        var rows = Equation.All.Count;

        var matrix = new Matrix
        {
            Coefficients = new decimal[rows][],
            Values = new Point[rows]
        };

        for(int y = 0; y < Equation.All.Count; y++)
        {
            var equation = Equation.All[y];
            matrix.Values[y] = equation.Value;
            matrix.Coefficients[y] = new decimal[columns];
            foreach(var (Name, Coefficient) in equation.Variables)
            {
                var index = Variable.Get(Name).Index;
                matrix.Coefficients[y][index] = Coefficient;
            }
        }

        return matrix;
    }
}