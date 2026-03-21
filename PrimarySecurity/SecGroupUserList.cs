using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web.UI.WebControls;

namespace PrimarySecurity
{
    public class SecGroupUserList : PrimaryList
    {
        #region private variables
        private SecGroupUserItem _secItem;
        #endregion

        #region public properties
        public SecGroupUserItem Item
        {
            set { this._secItem = value; }
            get { return this._secItem; }
        }
        #endregion

        #region public enums
        public enum LoadOption
        {
            LoadAll = 1,
            LoadWithNoneSelected = 2,
            LoadById = 3,
            LoadActive = 4,
            ByDistinctGroups = 5,
            ByFunctionsAllowed = 6,
			LoadByUsersId = 7
            //LoadOption Next
        }
        #endregion

        #region constructors
        public SecGroupUserList()
        {
            base.ClassName = "SecGroupUserList";
            this._secItem = new SecGroupUserItem();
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
                SecGroupUserItem item;

                while (dr.Read())
                {
                    System.Collections.ArrayList ar = GetColumnList(dr);
                    item = new SecGroupUserItem();
                    item.SecGroupUserId = ar.Contains("SecGroupUserId") ? (dr["SecGroupUserId"].Equals(System.DBNull.Value) ? item.SecGroupUserId : long.Parse(dr["SecGroupUserId"].ToString())) : item.SecGroupUserId;
                    item.SecGroupId = ar.Contains("SecGroupId") ? (dr["SecGroupId"].Equals(System.DBNull.Value) ? item.SecGroupId : long.Parse(dr["SecGroupId"].ToString())) : item.SecGroupId;
                    item.UsersId = ar.Contains("UsersId") ? (dr["UsersId"].Equals(System.DBNull.Value) ? item.UsersId : long.Parse(dr["UsersId"].ToString())) : item.UsersId;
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
                case LoadOption.ByDistinctGroups:
                    return getByDistinctGroupsCmd(lOption);

                case LoadOption.ByFunctionsAllowed:
                    return getByFunctionsAllowedCmd(lOption);
                				case LoadOption.LoadByUsersId:
						return getLoadByUsersIdCmd(lOption);

//LoadCase Next
                default:
                    return null;
            }
        }

        private SqlCommand getLoadByIdCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetSecGroupUser");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecGroupUserId", SqlDbType.Int);
                param2.Value = this.Item.SecGroupUserId;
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
                SqlCommand cmd = new SqlCommand("spGetSecGroupUser");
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
        private SqlCommand getByDistinctGroupsCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetSecGroupUser");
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
                CaughtException ce = new CaughtException(ex, this, "getByDistinctGroupsCmd");
                throw ce;
            }
        }


        private SqlCommand getByFunctionsAllowedCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetSecGroupUser");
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
                CaughtException ce = new CaughtException(ex, this, "getByDistinctGroupsCmd");
                throw ce;
            }
        }
        
		private SqlCommand getLoadByUsersIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetSecGroupUser");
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
				CaughtException ce = new CaughtException(ex, this, "getLoadByUsersIdCmd");
				throw ce;
			}
		}

			//LoadCommand Next

        #endregion

        #region save code
        public void Save(SecGroupUserItem.SaveOption sOption)
        {
            try
            {
                foreach (SecGroupUserItem item in this)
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
