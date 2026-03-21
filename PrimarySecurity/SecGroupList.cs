using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web.UI.WebControls;

namespace MedSuitesLib
{
	public class SecGroupList : PrimaryList
	{
		#region private variables
		private SecGroupItem _secItem;
		#endregion

		#region public properties
		public SecGroupItem Item
		{
			set{this._secItem = value;}
			get{return this._secItem;}
		}
		#endregion

		#region public enums
		public enum LoadOption
		{
			LoadAll = 1,
			LoadWithNoneSelected = 2,
			LoadById = 3,
			LoadActive = 4,
			LoadBySecGroupGridView = 5,
			LoadByHierarchy = 8,
			LoadByHierarchyAndApplication = 9
			//LoadOption Next
		}
		#endregion

		#region constructors
		public SecGroupList()
		{
			base.ClassName = "SecGroupList";
			this._secItem = new SecGroupItem();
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
				SecGroupItem item;

				while (dr.Read())
				{
					System.Collections.ArrayList ar = GetColumnList(dr);
					item = new SecGroupItem();
					item.SecGroupId = ar.Contains("SecGroupId") ? (dr["SecGroupId"].Equals(System.DBNull.Value) ? item.SecGroupId : long.Parse(dr["SecGroupId"].ToString())) : item.SecGroupId;
					item.GroupNameShort = ar.Contains("GroupNameShort") ? (dr["GroupNameShort"].ToString()) : item.GroupNameShort;
					item.GroupNameLong = ar.Contains("GroupNameLong") ? (dr["GroupNameLong"].ToString()) : item.GroupNameLong;
					item.Deleted = ar.Contains("Deleted") ? (dr["Deleted"].ToString()) : item.Deleted;
					item.CreatedById = ar.Contains("CreatedById") ? (dr["CreatedById"].Equals(System.DBNull.Value) ? item.CreatedById : long.Parse(dr["CreatedById"].ToString())) : item.CreatedById;
					item.CreatedDate = ar.Contains("CreatedDate") ? (dr["CreatedDate"].Equals(System.DBNull.Value) ? item.CreatedDate : DateTime.Parse(dr["CreatedDate"].ToString())) : item.CreatedDate;
					item.UpdatedById = ar.Contains("UpdatedById") ? (dr["UpdatedById"].Equals(System.DBNull.Value) ? item.UpdatedById : long.Parse(dr["UpdatedById"].ToString())) : item.UpdatedById;
					item.UpdatedDate = ar.Contains("UpdatedDate") ? (dr["UpdatedDate"].Equals(System.DBNull.Value) ? item.UpdatedDate : DateTime.Parse(dr["UpdatedDate"].ToString())) : item.UpdatedDate;
					item.Hierarchy = ar.Contains("Hierarchy") ? (dr["Hierarchy"].Equals(System.DBNull.Value) ? item.Hierarchy : long.Parse(dr["Hierarchy"].ToString())) : item.Hierarchy;
					item.ApplicationId = ar.Contains("ApplicationId") ? long.Parse(dr["ApplicationId"].ToString()) : item.ApplicationId;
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

									case LoadOption.LoadBySecGroupGridView:
						return getLoadBySecGroupGridViewCmd(lOption);

				case LoadOption.LoadByHierarchy:
					return getLoadByHierarchyCmd(lOption);

									case LoadOption.LoadByHierarchyAndApplication:
					return getLoadByHierarchyAndApplicationCmd(lOption);

					//LoadCase Next
				default:
					return null;
			}
		}

		private SqlCommand getLoadByIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSecGroup");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@SecGroupId", SqlDbType.Int);
				param2.Value = this.Item.SecGroupId;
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
				SqlCommand cmd = new SqlCommand("spGetSecGroup");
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

		
		private SqlCommand getLoadBySecGroupGridViewCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSecGroup");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("GroupNameLong", SqlDbType.VarChar);
				param2.Value = this.Item.GroupNameLong;
				cmd.Parameters.Add(param2);

				SqlParameter param3 = new SqlParameter("GroupNameShort", SqlDbType.VarChar);
				param3.Value = this.Item.GroupNameShort;
				cmd.Parameters.Add(param3);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getLoadBySecGroupGridViewCmd");
				throw ce;
			}
		}

			
		private SqlCommand getLoadByHierarchyCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSecGroup");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@UsersId", SqlDbType.Int);
				param2.Value = this.Item.UsersId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getLoadByHierarchyCmd");
				throw ce;
			}
		}

			
		private SqlCommand getLoadByHierarchyAndApplicationCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSecGroup");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@AccountId", SqlDbType.Int);
				param2.Value = this.Item.AccountId;
				cmd.Parameters.Add(param2);

				SqlParameter param3 = new SqlParameter("@UsersId", SqlDbType.Int);
				param3.Value = this.Item.UsersId;
				cmd.Parameters.Add(param3);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getLoadByHierarchyAndApplicationCmd");
				throw ce;
			}
		}

			//LoadCommand Next



		#endregion

		#region save code
		public void Save(SecGroupItem.SaveOption sOption)
		{
			try
			{
				foreach(SecGroupItem item in this)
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
}
