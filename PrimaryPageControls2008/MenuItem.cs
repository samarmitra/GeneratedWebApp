using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
	public class MenuItem : PrimaryItem
	{
		#region private variables
		private long _lngMenuId;
		private string _strMenu;
		private string _strDescription;
		private long _lngSortOrder;
		private bool _blActive = true;
		//PrivateVariables Next
		#endregion

		#region public properties
		public long MenuId
		{
			get { return _lngMenuId; }
			set { _lngMenuId = value; }
		}
		public string Menu
		{
			get { return _strMenu; }
			set { _strMenu = value; }
		}
		public string Description
		{
			get { return _strDescription; }
			set { _strDescription = value; }
		}
		public long SortOrder
		{
			get { return _lngSortOrder; }
			set { _lngSortOrder = value; }
		}
		public bool Active
		{
			get { return _blActive; }
			set { _blActive = value; }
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
			LoadById = 3,
            LoadByMenu = 4
			//LoadOption Next
		}
		#endregion

		#region constructors
		public MenuItem()
		{
			base.ClassName = "MenuItem";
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
						this.MenuId = SaveItem(cmd, true);
						break;

					case SaveOption.DeleteRow:
						SqlCommand cmdDelete = getDeleteRowCmd(sOption);
						this.MenuId = SaveItem(cmdDelete, true);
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
						this.MenuId = SaveItem(cnn, cmd, true);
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
				SqlCommand cmd = new SqlCommand("spSetMenu");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
				param1.Value = sOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@MenuId", SqlDbType.Int);
				param2.Value = this.@MenuId;
				cmd.Parameters.Add(param2);

				SqlParameter param3 = new SqlParameter("@Menu", SqlDbType.VarChar);
				param3.Value = this.@Menu;
				cmd.Parameters.Add(param3);

				SqlParameter param4 = new SqlParameter("@Description", SqlDbType.VarChar);
				param4.Value = this.@Description;
				cmd.Parameters.Add(param4);

				SqlParameter param5 = new SqlParameter("@SortOrder", SqlDbType.Int);
				param5.Value = this.@SortOrder;
				cmd.Parameters.Add(param5);

				SqlParameter param6 = new SqlParameter("@Active", SqlDbType.Bit);
				param6.Value = this.@Active;
				cmd.Parameters.Add(param6);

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
				SqlCommand cmd = new SqlCommand("spSetMenu");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
				param1.Value = sOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@MenuId", SqlDbType.Int);
				param2.Value = this.MenuId;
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
					this.MenuId = ar.Contains("MenuId") ? (dr["MenuId"].Equals(System.DBNull.Value) ? this.MenuId : long.Parse(dr["MenuId"].ToString())) : this.MenuId;
					this.Menu = ar.Contains("Menu") ? (dr["Menu"].ToString()) : this.Menu;
					this.Description = ar.Contains("Description") ? (dr["Description"].ToString()) : this.Description;
					this.SortOrder = ar.Contains("SortOrder") ? (dr["SortOrder"].Equals(System.DBNull.Value) ? this.SortOrder : long.Parse(dr["SortOrder"].ToString())) : this.SortOrder;
					this.Active = ar.Contains("Active") ? (dr["Active"].Equals(System.DBNull.Value) ? this.Active : dr["Active"].Equals(1)) : this.Active;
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
                case LoadOption.LoadByMenu:
                    return getLoadByMenuCmd(lOption);

					//LoadCase Next
				default:
					return null;
			}
		}

		private SqlCommand getLoadByIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetMenu");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@MenuId", SqlDbType.Int);
				param2.Value = this.MenuId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (Exception ex)
			{
				GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
				throw ce;
			}
		}

        private SqlCommand getLoadByMenuCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetMenu");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@Menu", SqlDbType.VarChar);
                param2.Value = this.Menu;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@Active", SqlDbType.Bit);
                param3.Value = this.Active;
                cmd.Parameters.Add(param3);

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
