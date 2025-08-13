namespace FCamara.CommissionCalculator.Domain.ValueObjects;

public record SalesCount
{
    public int Value { get; }

    public SalesCount(int value)
    {
        if (value < 0)
            throw new ArgumentException("Sales count cannot be negative", nameof(value));
        
        Value = value;
    }

    public static implicit operator int(SalesCount salesCount) => salesCount.Value;
    public static implicit operator SalesCount(int value) => new(value);
}