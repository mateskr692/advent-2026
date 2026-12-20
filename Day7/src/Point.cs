public record struct Point(decimal X, decimal Y)
{
    public static Point Parse(string s)
    {
        var split = s.Split(',');
        return new Point(X: Convert.ToDecimal(split[0]), Y:Convert.ToDecimal(split[1]));
    }

    public static Point operator +(Point left, Point right) => new(left.X+right.X, left.Y+right.Y);
    public static Point operator -(Point left, Point right) => new(left.X-right.X, left.Y-right.Y);
    public static Point operator *(Point left, Point right) => new(left.X*right.X, left.Y*right.Y);
    public static Point operator /(Point left, Point right) => new(left.X/right.X, left.Y/right.Y);
    public static Point operator *(Point left, decimal value) => new(left.X*value, left.Y*value);
    public static Point operator /(Point left, decimal value) => new(left.X/value, left.Y/value);
    public static bool operator ==(Point left, decimal value) => left.X == value && left.Y == value;
    public static bool operator !=(Point left, decimal value) => !(left == value);
}