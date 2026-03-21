using System;

namespace PrimaryPageControls2008
{
	/// <summary>
	/// Summary description for PrimaryDateTime.
	/// </summary>
	public class PrimaryDateTime
	{
		public PrimaryDateTime()
		{
		}
		public static string GetCurrentFiscalYear()
		{
			DateTime dt = System.DateTime.Now;
			if (dt.Month >= 7)
			{
				return Convert.ToString((dt.Year + 1));
			}
			else
			{
				return dt.Year.ToString();
			}
		}
		public static System.DateTime GetNextWeekMonday()
		{
			switch (System.DateTime.Today.DayOfWeek)
			{
				case DayOfWeek.Monday:
					return System.DateTime.Today.AddDays(7);
				case DayOfWeek.Tuesday:
					return System.DateTime.Today.AddDays(6);
				case DayOfWeek.Wednesday:
					return System.DateTime.Today.AddDays(5);
				case DayOfWeek.Thursday:
					return System.DateTime.Today.AddDays(4);
				case DayOfWeek.Friday:
					return System.DateTime.Today.AddDays(3);
				case DayOfWeek.Saturday:
					return System.DateTime.Today.AddDays(2);
				case DayOfWeek.Sunday:
					return System.DateTime.Today.AddDays(1);
				default:
					return System.DateTime.Today;
			}
		}
		public static System.DateTime GetCurrentWeekMonday()
		{
			switch (System.DateTime.Today.DayOfWeek)
			{
				case DayOfWeek.Monday:
					return System.DateTime.Today.AddDays(0);
				case DayOfWeek.Tuesday:
					return System.DateTime.Today.AddDays(-1);
				case DayOfWeek.Wednesday:
					return System.DateTime.Today.AddDays(-2);
				case DayOfWeek.Thursday:
					return System.DateTime.Today.AddDays(-3);
				case DayOfWeek.Friday:
					return System.DateTime.Today.AddDays(-4);
				case DayOfWeek.Saturday:
					return System.DateTime.Today.AddDays(-5);
				case DayOfWeek.Sunday:
					return System.DateTime.Today.AddDays(-6);
				default:
					return System.DateTime.Today;
			}
		}
		public static System.DateTime GetCurrentMonthStartDate()
		{
			return Convert.ToDateTime(System.DateTime.Now.Month.ToString() + 
				"/1/" + System.DateTime.Now.Year.ToString());
		}
		public static System.DateTime GetNextMonthStartDate()
		{
			System.DateTime dt = System.DateTime.Now.AddMonths(1);
			return Convert.ToDateTime(dt.Month.ToString() + 
				"/1/" + dt.Year.ToString());
		}
		public static bool IsValidDate(object o)
		{
			System.DateTime dt;
			try
			{
				dt = Convert.ToDateTime(o);
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}


