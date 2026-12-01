namespace Api.Services;

public static class Money
{
    // Stripe wants integer minor units: 10.99 USD -> 1099.
    // (long)(price * 100) is wrong: it truncates silently, so a value with a third
    // decimal place would lose money without anyone noticing. Fail loudly instead.
    public static long ToMinorUnits(decimal amount)
    {
        var minor = amount * 100m;
        if (minor != decimal.Truncate(minor))
            throw new ArgumentException($"Amount {amount} has more than 2 decimal places.", nameof(amount));

        return decimal.ToInt64(minor); // throws OverflowException instead of wrapping around
    }
}
