using System.Globalization;

namespace Recept.Services;

/// <summary>
/// Använder ISOWeek för att beräkna veckonummer och veckans måndag enligt ISO 8601.
/// En vecka börjar på måndag, och veckonumret kan tillhöra ett annat år än kalenderåret.
/// </summary>
public static class WeekHelper
{
    public static int GetWeekNumber(DateOnly date)
    {
        return ISOWeek.GetWeekOfYear(
            date.ToDateTime(TimeOnly.MinValue));
    }

    public static int GetWeekYear(DateOnly date)
    {
        return ISOWeek.GetYear(
            date.ToDateTime(TimeOnly.MinValue));
    }

    public static DateOnly GetMonday(int year, int week)
    {
        int weeksInYear = ISOWeek.GetWeeksInYear(year);

        if (week < 1 || week > weeksInYear)
        {
            throw new ArgumentOutOfRangeException(
                nameof(week),
                $"År {year} har bara {weeksInYear} veckor.");
        }

        return DateOnly.FromDateTime(
            ISOWeek.ToDateTime(year, week, DayOfWeek.Monday));
    }
}
