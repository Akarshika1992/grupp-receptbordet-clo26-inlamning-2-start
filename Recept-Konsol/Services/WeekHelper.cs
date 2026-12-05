using System.Globalization;

namespace Recept.Services;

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
        return DateOnly.FromDateTime(
            ISOWeek.ToDateTime(year, week, DayOfWeek.Monday));
    }
}
