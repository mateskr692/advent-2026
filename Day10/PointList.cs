using System.Collections;

public class PointList : IReadOnlyList<Point>, IEquatable<PointList>
{
    private readonly Point[] _points;
    public PointList(IEnumerable<Point> points) => _points = [.. points];

    public int Count => _points.Length;
    public Point this[int index] => _points[index];

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerator<Point> GetEnumerator()
    {
        foreach (Point point in _points)
            yield return point;
    }

    public override bool Equals(object? obj) => Equals(obj as PointList);
    public bool Equals(PointList? other)
    {
        if (other is null || Count != other.Count)
            return false;
            
        for (int i = 0; i < Count; i++)
        {
            if (_points[i] != other._points[i])
                return false;
        }

        return true;
    }
    public static bool operator ==(PointList? left, PointList? right) =>
        EqualityComparer<PointList>.Default.Equals(left, right);

    public static bool operator !=(PointList? left, PointList? right) =>
        !EqualityComparer<PointList>.Default.Equals(left, right);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (Point point in _points)
            hash.Add(point);

        return hash.ToHashCode();
    }
}