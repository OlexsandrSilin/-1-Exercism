public class Clock : IEquatable<Clock>
{
    private readonly int _totalMinutes;
    private const int MinutesInDay = 1440; // 24 * 60

    public int Hours => _totalMinutes / 60;
    public int Minutes => _totalMinutes % 60;

    public Clock(int hours, int minutes)
    {
        int rawMinutes = (hours * 60) + minutes;
        
        _totalMinutes = ((rawMinutes % MinutesInDay) + MinutesInDay) % MinutesInDay;
    }

    public Clock Add(int minutesToAdd)
    {
        return new Clock(0, _totalMinutes + minutesToAdd);
    }

    public Clock Subtract(int minutesToSubtract)
    {
        return new Clock(0, _totalMinutes - minutesToSubtract);
    }

    public override string ToString()
    {
        return $"{Hours:D2}:{Minutes:D2}";
    }


    public bool Equals(Clock other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        
        return _totalMinutes == other._totalMinutes;
    }

    public override bool Equals(object obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        
        return Equals((Clock)obj);
    }

    public override int GetHashCode()
    {
        return _totalMinutes.GetHashCode();
    }

    public static bool operator ==(Clock left, Clock right)
    {
        if (ReferenceEquals(left, null))
        {
            return ReferenceEquals(right, null);
        }
        return left.Equals(right);
    }

    public static bool operator !=(Clock left, Clock right)
    {
        return !(left == right);
    }
}