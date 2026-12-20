namespace HouseholdBudgetManager.Data;

internal static class MoneyConverter
{
    public static long ToCents(decimal value)
    {
        decimal rounded = decimal.Round(value, 2, MidpointRounding.AwayFromZero);
        return checked((long)(rounded * 100m));
    }

    public static decimal FromCents(long cents) => cents / 100m;
}
