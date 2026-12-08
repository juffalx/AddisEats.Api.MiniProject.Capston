using System.Globalization;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public static class Formatting
{
    private static readonly TimeZoneInfo AddisTimeZone = Resolve();

    private static TimeZoneInfo Resolve()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
        }
    }

    public static string Etb(decimal amount) =>
        $"{amount.ToString("N2", CultureInfo.InvariantCulture)} ETB";

    public static string LocalTime(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(utc, AddisTimeZone)
            .ToString("HH:mm, d MMMM yyyy", CultureInfo.InvariantCulture);

    public static string Reference(int id, DateTime utc)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utc, AddisTimeZone);
        return $"AE-{local:yyyy}-{id:D4}";
    }
}