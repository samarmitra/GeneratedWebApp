using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web.UI.WebControls;

	public class SessionStatsList : PrimaryList
	{
		#region private variables
		private SessionStatsItem _sesItem;
		#endregion

		#region public properties
		public SessionStatsItem Item
		{
			set{this._sesItem = value;}
			get{return this._sesItem;}
		}
		#endregion

		#region public enums
		public enum LoadOption
		{
			LoadAll = 1,
			LoadWithNoneSelected = 2,
			LoadById = 3,
			LoadActive = 4
			//LoadOption Next
		}
		#endregion

		#region constructors
		public SessionStatsList()
		{
			base.ClassName = "SessionStatsList";
			this._sesItem = new SessionStatsItem();
		}
		#endregion

		#region override public functions
		public override DataSet GetDataSet(Object lOption)
		{
			AppSettings app = new AppSettings();
			app.LoadSettings();
			SqlConnection cnn = new SqlConnection(app.DBCnnString);
			SqlCommand cmd = this.getLoadCmd((LoadOption)lOption);
			cmd.Connection = cnn;
			cnn.Open();

			DataSet ds = new DataSet();
			SqlDataAdapter adapter = new SqlDataAdapter(cmd);
			adapter.Fill(ds, "tbl");
			cnn.Close();
			return ds;
		}
		public SqlDataSource GetSqlDataSource(Object lOption)
		{
			SqlDataSource sqlSource = new SqlDataSource();
			AppSettings app = new AppSettings();
			app.LoadSettings();
			sqlSource.ConnectionString = app.DBCnnString;
			sqlSource.SelectCommandType = SqlDataSourceCommandType.Text;
			sqlSource.SelectCommand = "exec spGetSessionStats " + Convert.ToString((int)lOption);
			return sqlSource;
		}
		#endregion

		#region load code
		public void Load(LoadOption lOption)
		{
			try
			{
				SqlDataReader dr;
				AppSettings app = new AppSettings();
				app.LoadSettings();
				SqlConnection cnn = new SqlConnection(app.DBCnnString);
				SqlCommand cmd = getLoadCmd(lOption);
				cmd.Connection = cnn;
				cnn.Open();
				dr = cmd.ExecuteReader();
				SessionStatsItem item;

				while (dr.Read())
				{
					System.Collections.ArrayList ar = GetColumnList(dr);
					item = new SessionStatsItem();
					item.SessionStatsId = ar.Contains("SessionStatsId") ? (dr["SessionStatsId"].Equals(System.DBNull.Value) ? item.SessionStatsId : long.Parse(dr["SessionStatsId"].ToString())) : item.SessionStatsId;
					item.Active = ar.Contains("Active") ? (dr["Active"].ToString()) : item.Active;
					item.UsersId = ar.Contains("UsersId") ? (dr["UsersId"].Equals(System.DBNull.Value) ? item.UsersId : long.Parse(dr["UsersId"].ToString())) : item.UsersId;
					item.SessionId = ar.Contains("SessionId") ? (dr["SessionId"].ToString()) : item.SessionId;
					item.Browser = ar.Contains("Browser") ? (dr["Browser"].ToString()) : item.Browser;
					item.IPAddress = ar.Contains("IPAddress") ? (dr["IPAddress"].ToString()) : item.IPAddress;
					item.OSVersion = ar.Contains("OSVersion") ? (dr["OSVersion"].ToString()) : item.OSVersion;
					item.InsertDateTime = ar.Contains("InsertDateTime") ? (dr["InsertDateTime"].Equals(System.DBNull.Value) ? item.InsertDateTime : DateTime.Parse(dr["InsertDateTime"].ToString())) : item.InsertDateTime;
					//DataReader NextItem
					base.Add(item);
				}

				dr.Close();
				dr = null;
				cnn.Close();
				cmd = null;
				cnn = null;
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		private static System.Collections.ArrayList GetColumnList(SqlDataReader dr)
		{
			System.Collections.ArrayList ar = new System.Collections.ArrayList();
			for (int i = 0; i < dr.FieldCount; i++)
			{
				ar.Add(dr.GetName(i));
			}
			return ar;
		}

		private SqlCommand getLoadCmd(LoadOption lOption)
		{
			switch (lOption)
			{
				case LoadOption.LoadById:
					return getLoadByIdCmd(lOption);
				case LoadOption.LoadAll:
					return getLoadAllCmd(lOption);
				case LoadOption.LoadWithNoneSelected:
					return getLoadAllCmd(lOption);

					//LoadCase Next
				default:
					return null;
			}
		}

		private SqlCommand getLoadByIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSessionStats");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@SessionStatsId", SqlDbType.Int);
				param2.Value = this.Item.SessionStatsId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		private SqlCommand getLoadAllCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSessionStats");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				return cmd;
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		//LoadCommand Next
		#endregion

		#region save code
		public void Save(SessionStatsItem.SaveOption sOption)
		{
			try
			{
				foreach(SessionStatsItem item in this)
				{
					item.Save(sOption);
				}
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}
		#endregion
	}
