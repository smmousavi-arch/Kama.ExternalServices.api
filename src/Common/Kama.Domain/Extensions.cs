namespace Kama.Domain;

public static class Extensions
{
    public static PersianDate ToPersian(this DateTime dateTime)
    {
        try
        {
            return new PersianDate(dateTime);
        }
        catch
        {
            return null;
        }
    }

    public static string ToPersianString(this DateTime dateTime)
    {
        try
        {
            return new PersianDate(dateTime).ToString();
        }
        catch
        {
            return string.Empty;
        }
    }

    public static string ToPersianString(this DateOnly dateOnly)
    {
        try
        {
            var dateTime = new DateTime(dateOnly.Year, dateOnly.Month, dateOnly.Day);
            return new PersianDate(dateTime).ToString();
        }
        catch
        {
            return string.Empty;
        }
    }


    public static string ToPersianString(this DateTime? dateTime)
    {
        try
        {
            if (dateTime == null)
            {
                return "";
            }

            return new PersianDate(dateTime).ToString();
        }
        catch
        {
            return string.Empty;
        }
    }

    public static DateTime? ToGregorianDate(string persianDate)
    {
        if (persianDate == null)
        {
            return null;
        }

        DateTime? dt = null;
        try
        {
            dt = new PersianDate(persianDate).ToChristianDate();
        }
        catch
        {
            //ignore
        }

        return dt;
    }
}
