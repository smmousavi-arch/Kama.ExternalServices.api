using System.Globalization;

namespace Kama.Domain;

public class PersianDate : IComparable<PersianDate>, IComparable
{
    private static readonly PersianCalendar pc = new PersianCalendar();
    private readonly string[] dayNames = new string[] { "یکم", "دوم", "سوم", "چهارم", "پنجم", "ششم", "هفتم", "هشتم", "نهم", "دهم", "یازدهم", "دوازدهم", "سیزدهم", "چهاردهم", "پانزدهم", "شانزدهم", "هفدهم", "هجدهم", "نوزدهم", "بیستم", "بیست و یکم", "بیست و دوم", "بیست و سوم", "بیست و چهارم", "بیست و پنجم", "بیست و شمم", "بیست و هفتم", "بیست و هشتم", "بیست و نهم", "سی ام", "سی و یکم" };
    private readonly string[] weekDayNames = new string[] { "شنبه", "یکشنبه", "دوشنبه", "سه شنبه", "چهارشنبه", "پنجشنبه", "جمعه" };

    public PersianDate()
        : this(pc.GetYear(DateTime.Today), pc.GetMonth(DateTime.Today), pc.GetDayOfMonth(DateTime.Today))
    {

    }
    public PersianDate(DateTime christianDate)
        : this(pc.GetYear(christianDate), pc.GetMonth(christianDate), pc.GetDayOfMonth(christianDate))
    {
    }


    public PersianDate(DateTime? christianDate)
    {
        try
        {
            Year = pc.GetYear(christianDate.GetValueOrDefault());
            Month = pc.GetMonth(christianDate.GetValueOrDefault());
            Day = pc.GetDayOfMonth(christianDate.GetValueOrDefault());
        }
        catch
        {
            //ignore
        }
    }
    public PersianDate(int year, int month, int day)
    {
        Year = year;
        Month = month;
        Day = day;
    }

    public PersianDate(string persianDate)
    {
        if (string.IsNullOrEmpty(persianDate))
        {
            throw new Exception("Persian date string is invalid. Persian date string is empty or null.");
        }

        if (persianDate.Length != 10)
        {
            throw new Exception("Persian date string is invalid. Value of persian date string is invalid");
        }

        if (persianDate[4] != persianDate[7])
        {
            throw new Exception("Persian date string is invalid. Date segment seperator is invalid.");
        }

        if (persianDate[4] != '/' && persianDate[4] != '-')
        {
            throw new Exception("Persian date string is invalid. Date segment seperator most be slash or dash.");
        }

        string[] segments = persianDate.Split(persianDate[4]);
        if (segments.Length != 3)
        {
            throw new Exception("Persian date string is invalid. Value of persian date string is invalid");
        }

        int y = Convert.ToInt32(segments[0]);
        int m = Convert.ToInt32(segments[1]);
        int d = Convert.ToInt32(segments[2]);

        if (y < 1000 || y > 9999)
        {
            throw new Exception("Persian date string is invalid. Value of year is invalid");
        }

        if (m < 1 || m > 12)
        {
            throw new Exception("Persian date string is invalid. Value of maonth is invalid");
        }

        if (m < 7 && d > 31)
        {
            throw new Exception("Persian date string is invalid. Value of day is invalid");
        }

        if (m > 6 && d > 30)
        {
            throw new Exception("Persian date string is invalid. Value of day is invalid");
        }

        Day = d;
        Month = m;
        Year = y;
    }

    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public override string ToString()
    {
        string y = Year.ToString();
        string m = Month > 9 ? Month.ToString() : "0" + Month.ToString();
        string d = Day > 9 ? Day.ToString() : "0" + Day.ToString();
        if (Year < 1 || Month < 1 || Day < 1)
        {
            return string.Empty;
        }
        else
        {
            return string.Format("{0}/{1}/{2}", y, m, d);
        }
    }
    public MonthType MonthName => (MonthType)Month;
    public string DayName => dayNames[Day - 1];
    public string WeekDayName
    {
        get
        {
            int d = 0;
            if (ToChristianDate().DayOfWeek == DayOfWeek.Saturday)
            {
                d = 0;
            }
            else
            {
                d = (int)ToChristianDate().DayOfWeek;
                d++;
            }

            return weekDayNames[d];
        }
    }

    public bool FormatIsValid(string persianDate)
    {
        if (string.IsNullOrEmpty(persianDate))
        {
            return false;
        }

        if (persianDate.Length != 10)
        {
            return false;
        }

        if (persianDate[4] != persianDate[7])
        {
            return false;
        }

        if (persianDate[4] != '/' && persianDate[4] != '-')
        {
            return false;
        }

        string[] segments = persianDate.Split(persianDate[4]);
        if (segments.Length != 3)
        {
            return false;
        }

        foreach (char c in persianDate)
        {
            if (!"-/0123456789".ToCharArray().Any(Ci => Ci == c))
            {
                return false;
            }
        }

        int y = Convert.ToInt32(segments[0]);
        int m = Convert.ToInt32(segments[1]);
        int d = Convert.ToInt32(segments[2]);

        if (y < 1000 || y > 9999)
        {
            return false;
        }

        if (m < 1 || m > 12)
        {
            return false;
        }

        if (d < 1 || m < 7 && d > 31)
        {
            return false;
        }

        if (m > 6 && d > 30)
        {
            return false;
        }

        return true;
    }

    public DateTime ToChristianDate()
    {
        return pc.ToDateTime(Year, Month, Day, DateTime.Today.Hour, DateTime.Today.Minute, DateTime.Today.Second, DateTime.Today.Millisecond);
    }
    public PersianDate FromString(string persianDate)
    {
        if (!FormatIsValid(persianDate))
        {
            return null;
        }

        string[] segments = persianDate.Split(persianDate[4]);

        int y = int.Parse(segments[0]);
        int m = int.Parse(segments[1]);
        int d = int.Parse(segments[2]);
        if (m < 1 || m > 12)
        {
            return null;
        }

        if (d < 1)
        {
            return null;
        }

        if (m > 6 && d > 30)
        {
            return null;
        }
        else if (m < 7 && d > 31)
        {
            return null;
        }

        return new PersianDate(y, m, d);
    }
    public PersianDate Tomorrow()
    {
        return new PersianDate(ToChristianDate().AddDays(1));
    }
    public PersianDate Yesterday()
    {
        return new PersianDate(ToChristianDate().AddDays(-1));
    }
    public PersianDate NextMonth()
    {
        return new PersianDate(ToChristianDate().AddMonths(1));
    }
    public PersianDate PriorMonth()
    {
        return new PersianDate(ToChristianDate().AddMonths(-1));
    }
    public PersianDate NextYear()
    {
        return new PersianDate(ToChristianDate().AddYears(1));
    }
    public PersianDate PriorYear()
    {
        return new PersianDate(ToChristianDate().AddYears(-1));
    }
    public PersianDate AddDays(int n)
    {
        return new PersianDate(ToChristianDate().AddDays(n));
    }
    public PersianDate AddMonths(int n)
    {
        return new PersianDate(ToChristianDate().AddMonths(n));
    }
    public PersianDate AddYears(int n)
    {
        return new PersianDate(ToChristianDate().AddYears(n));
    }

    #region IComparable<PersianDate> Members
    /// <summary>
    /// Compare value whit other date.
    /// </summary>
    /// <param name="date">Value to compare with control value.</param>
    /// <returns></returns>
    public int CompareTo(PersianDate? other)
    {
        return DateTime.Compare(ToChristianDate(), other!.ToChristianDate());
    }
    public int CompareTo(object? obj)
    {
        var d = (PersianDate)obj;
        return CompareTo(d!);
    }
    #endregion
}
