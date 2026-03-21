using System;

namespace PrimaryPageControls2008
{
	/// <summary>
	/// Calss to format strings, numbers, etc
	/// </summary>
	public class PrimaryFormatter
	{
		public PrimaryFormatter()
		{
		}

		public string getDBNumber(string strVal)
		{
			if (IsNumeric(strVal.Trim()))
			{
				return strVal.Trim();
			}
			else
			{
				return "0";
			}
		}

		public bool IsNumeric(object val)
		{
			double dbl = 0;
			try
			{
				dbl = Convert.ToDouble(val);
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}
