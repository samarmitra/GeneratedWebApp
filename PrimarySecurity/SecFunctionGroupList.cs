using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web.UI.WebControls;

namespace PrimarySecurity
{
	public class SecFunctionGroupList : PrimaryList
	{
		#region private variables
		private SecFunctionGroupItem _secItem;
		#endregion

		#region public properties
		public SecFunctionGroupItem Item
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
            BySecFunctionId = 5,
            LoadBySecGroupId = 6
			//LoadOption Next
		}
		#endregion

		#region constructors
		public SecFunctionGroupList()
		{
			base.ClassName = "SecFunctionGroupList";
			this._secItem = new SecFunctionGroupItem();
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
				SecFunctionGroupItem item;

				while (dr.Read())
				{
					System.Collections.ArrayList ar = GetColumnList(dr);
					item = new SecFunctionGroupItem();
					item.SecFunctionGroupId = ar.Contains("SecFunctionGroupId") ? (dr["SecFunctionGroupId"].Equals(System.DBNull.Value) ? item.SecFunctionGroupId : long.Parse(dr["SecFunctionGroupId"].ToString())) : item.SecFunctionGroupId;
					item.SecFunctionId = ar.Contains("SecFunctionId") ? (dr["SecFunctionId"].Equals(System.DBNull.Value) ? item.SecFunctionId : long.Parse(dr["SecFunctionId"].ToString())) : item.SecFunctionId;
					item.SecGroupId = ar.Contains("SecGroupId") ? (dr["SecGroupId"].Equals(System.DBNull.Value) ? item.SecGroupId : long.Parse(dr["SecGroupId"].ToString())) : item.SecGroupId;
					item.Deleted = ar.Contains("Deleted") ? (dr["Deleted"].ToString()) : item.Deleted;
					item.CreatedById = ar.Contains("CreatedById") ? (dr["CreatedById"].Equals(System.DBNull.Value) ? item.CreatedById : long.Parse(dr["CreatedById"].ToString())) : item.CreatedById;
					item.CreatedDate = ar.Contains("CreatedDate") ? (dr["CreatedDate"].Equals(System.DBNull.Value) ? item.CreatedDate : DateTime.Parse(dr["CreatedDate"].ToString())) : item.CreatedDate;
					item.UpdatedById = ar.Contains("UpdatedById") ? (dr["UpdatedById"].Equals(System.DBNull.Value) ? item.UpdatedById : long.Parse(dr["UpdatedById"].ToString())) : item.UpdatedById;
					item.UpdatedDate = ar.Contains("UpdatedDate") ? (dr["UpdatedDate"].Equals(System.DBNull.Value) ? item.UpdatedDate : DateTime.Parse(dr["UpdatedDate"].ToString())) : item.UpdatedDate;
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

                case LoadOption.BySecFunctionId:
                    return getBySecFunctionIdCmd(lOption);

                case LoadOption.LoadBySecGroupId:
                    return getLoadBySecGroupIdCmd(lOption);



//LoadCase Next
				default:
					return null;
			}
		}

		private SqlCommand getLoadByIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSecFunctionGroup");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
				param2.Value = this.Item.SecFunctionGroupId;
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
				SqlCommand cmd = new SqlCommand("spGetSecFunctionGroup");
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

		
		private SqlCommand getLoadBySecFunctionGroupIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSecFunctionGroup");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
				param2.Value = this.Item.SecFunctionGroupId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getLoadBySecFunctionGroupIdCmd");
				throw ce;
			}
		}
        private SqlCommand getBySecFunctionIdCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetSecFunctionGroup");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecFunctionId", SqlDbType.Int);
                param2.Value = this.Item.SecFunctionId;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (CaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                CaughtException ce = new CaughtException(ex, this, "getBySecFunctionIdCmd");
                throw ce;
            }
        }


        private SqlCommand getLoadBySecGroupIdCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetSecFunctionGroup");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecGroupId", SqlDbType.Int);
                param2.Value = this.Item.SecGroupId;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (CaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                CaughtException ce = new CaughtException(ex, this, "getLoadBySecGroupIdCmd");
                throw ce;
            }
        }

			//LoadCommand Next

		#endregion

		#region save code
		public void Save(SecFunctionGroupItem.SaveOption sOption)
		{
			try
			{
				foreach(SecFunctionGroupItem item in this)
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
