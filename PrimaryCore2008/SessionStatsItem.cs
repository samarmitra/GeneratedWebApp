using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
	public class SessionStatsItem : PrimaryItem
	{
		#region private variables
		private long _lngSessionStatsId;
		private string _strActive;
		private long _lngUsersId;
		private string _strSessionId;
		private string _strBrowser;
		private string _strIPAddress;
		private string _strOSVersion;
		private DateTime _dtInsertDateTime;
		//PrivateVariables Next
		#endregion

		#region public properties
		public long SessionStatsId
		{
			get { return _lngSessionStatsId; }
			set { _lngSessionStatsId = value; }
		}
		public string Active
		{
			get { return _strActive; }
			set { _strActive = value; }
		}
		public long UsersId
		{
			get { return _lngUsersId; }
			set { _lngUsersId = value; }
		}
		public string SessionId
		{
			get { return _strSessionId; }
			set { _strSessionId = value; }
		}
		public string Browser
		{
			get { return _strBrowser; }
			set { _strBrowser = value; }
		}
		public string IPAddress
		{
			get { return _strIPAddress; }
			set { _strIPAddress = value; }
		}
		public string OSVersion
		{
			get { return _strOSVersion; }
			set { _strOSVersion = value; }
		}
		public DateTime InsertDateTime
		{
			get { return _dtInsertDateTime; }
			set { _dtInsertDateTime = value; }
		}
		//PublicProperties Next
		#endregion

		#region public enums
		public enum SaveOption
		{
			SaveRow = 1,
			DeleteRow = 2
			//SaveOption Next
		}
		public enum LoadOption
		{
			LoadAll = 1,
			LoadWithNoneSelected = 2,
			LoadById = 3
			//LoadOption Next
		}
		#endregion

		#region constructors
		public SessionStatsItem()
		{
			base.ClassName = "SessionStatsItem";
		}
		#endregion

		#region save code
		public void Save(SaveOption sOption)
		{
			try
			{
				switch (sOption)
				{
					case SaveOption.SaveRow:
						SqlCommand cmd = getSaveRowCmd(sOption);
						this.SessionStatsId = SaveItem(cmd, true);
						break;

					case SaveOption.DeleteRow:
						SqlCommand cmdDelete = getDeleteRowCmd(sOption);
						this.SessionStatsId = SaveItem(cmdDelete, true);
						break;

						//SaveCase Next1
					default:
						break;
				}
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		public void Save(SaveOption sOption, ref long id)
		{
			try
			{
				switch (sOption)
				{
					case SaveOption.SaveRow:
						SqlCommand cmd = getSaveRowCmd(sOption);
						id = SaveItem(cmd, true);
						break;

						//SaveCase Next2
					default:
						break;
				}
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		public void Save(SaveOption sOption, SqlConnection cnn)
		{
			try
			{
				switch (sOption)
				{
					case SaveOption.SaveRow:
						SqlCommand cmd = getSaveRowCmd(sOption);
						this.SessionStatsId = SaveItem(cnn, cmd, true);
						break;

						//SaveCase Next3
					default:
						break;
				}
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		public override void Save(object sOption, ref long id)
		{
			this.Save((SaveOption)sOption, ref id);
		}

		private SqlCommand getSaveRowCmd(SaveOption sOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spSetSessionStats");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
				param1.Value = sOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@SessionStatsId", SqlDbType.Int);
				param2.Value = this.@SessionStatsId;
				cmd.Parameters.Add(param2);

				SqlParameter param3 = new SqlParameter("@Active", SqlDbType.VarChar);
				param3.Value = this.@Active;
				cmd.Parameters.Add(param3);

				SqlParameter param4 = new SqlParameter("@UsersId", SqlDbType.Int);
				param4.Value = this.@UsersId;
				cmd.Parameters.Add(param4);

				SqlParameter param5 = new SqlParameter("@SessionId", SqlDbType.VarChar);
				param5.Value = this.@SessionId;
				cmd.Parameters.Add(param5);

				SqlParameter param6 = new SqlParameter("@Browser", SqlDbType.VarChar);
				param6.Value = this.@Browser;
				cmd.Parameters.Add(param6);

				SqlParameter param7 = new SqlParameter("@IPAddress", SqlDbType.VarChar);
				param7.Value = this.@IPAddress;
				cmd.Parameters.Add(param7);

				SqlParameter param8 = new SqlParameter("@OSVersion", SqlDbType.VarChar);
				param8.Value = this.@OSVersion;
				cmd.Parameters.Add(param8);

				SqlParameter param9 = new SqlParameter("@InsertDateTime", SqlDbType.DateTime);
				param9.Value = this.@InsertDateTime.Equals(DateTime.Parse("1/1/0001")) ? DateTime.Parse("1/1/1900") : this.InsertDateTime;
				cmd.Parameters.Add(param9);

				//CmdParameters Next
				SqlParameter paramIdentityValue = new SqlParameter("@IdentityValue", SqlDbType.Int, 0, ParameterDirection.Output, false, 0, 0, "", DataRowVersion.Default, null);
				cmd.Parameters.Add(paramIdentityValue);

				return cmd;
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		private SqlCommand getDeleteRowCmd(SaveOption sOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spSetSessionStats");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
				param1.Value = sOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@SessionStatsId", SqlDbType.Int);
				param2.Value = this.SessionStatsId;
				cmd.Parameters.Add(param2);

				SqlParameter paramIdentityValue = new SqlParameter("@IdentityValue", SqlDbType.Int, 0, ParameterDirection.Output, false, 0, 0, "", DataRowVersion.Default, null);
				cmd.Parameters.Add(paramIdentityValue);

				return cmd;
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

		//SaveCommand Next
		#endregion

		#region load code
		public void Load(LoadOption lOption)
		{
			try
			{
				this.Found = false;
				SqlDataReader dr;
				AppSettings app = new AppSettings();
				app.LoadSettings();
				SqlConnection cnn = new SqlConnection(app.DBCnnString);
				SqlCommand cmd = getLoadCmd(lOption);
				cmd.Connection = cnn;
				cnn.Open();
				dr = cmd.ExecuteReader();

				if (dr.Read())
				{
					System.Collections.ArrayList ar = GetColumnList(dr);
					this.Found = true;
					this.SessionStatsId = ar.Contains("SessionStatsId") ? (dr["SessionStatsId"].Equals(System.DBNull.Value) ? this.SessionStatsId : long.Parse(dr["SessionStatsId"].ToString())) : this.SessionStatsId;
					this.Active = ar.Contains("Active") ? (dr["Active"].ToString()) : this.Active;
					this.UsersId = ar.Contains("UsersId") ? (dr["UsersId"].Equals(System.DBNull.Value) ? this.UsersId : long.Parse(dr["UsersId"].ToString())) : this.UsersId;
					this.SessionId = ar.Contains("SessionId") ? (dr["SessionId"].ToString()) : this.SessionId;
					this.Browser = ar.Contains("Browser") ? (dr["Browser"].ToString()) : this.Browser;
					this.IPAddress = ar.Contains("IPAddress") ? (dr["IPAddress"].ToString()) : this.IPAddress;
					this.OSVersion = ar.Contains("OSVersion") ? (dr["OSVersion"].ToString()) : this.OSVersion;
					this.InsertDateTime = ar.Contains("InsertDateTime") ? (dr["InsertDateTime"].Equals(System.DBNull.Value) ? this.InsertDateTime : DateTime.Parse(dr["InsertDateTime"].ToString())) : this.InsertDateTime;
					//DataReader NextItem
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
				param2.Value = this.SessionStatsId;
				cmd.Parameters.Add(param2);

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
	}
