using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web.UI.WebControls;
namespace PrimarySecurity
{

    public class UsersList : PrimaryList
    {
        #region private variables
        private UsersItem _useItem;
        #endregion

        #region public properties
        public UsersItem Item
        {
            set { this._useItem = value; }
            get { return this._useItem; }
        }
        #endregion

        #region public enums
        public enum LoadOption
        {
            LoadAll = 1,
            LoadWithNoneSelected = 2,
            LoadById = 3,
            LoadActive = 4,
			ByPersonIdForSessionVars = 5,
			LoadByPersonId = 7
            //LoadOption Next
        }
        #endregion

        #region constructors
        public UsersList()
        {
            base.ClassName = "UsersList";
            this._useItem = new UsersItem();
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
                UsersItem item;

                while (dr.Read())
                {
                    System.Collections.ArrayList ar = GetColumnList(dr);
                    item = new UsersItem();
                    item.UsersId = ar.Contains("UsersId") ? (dr["UsersId"].Equals(System.DBNull.Value) ? item.UsersId : long.Parse(dr["UsersId"].ToString())) : item.UsersId;
                    item.Username = ar.Contains("Username") ? (dr["Username"].ToString()) : item.Username;
                    item.Password = ar.Contains("Password") ? (dr["Password"].ToString()) : item.Password;
                    item.SessionId = ar.Contains("SessionId") ? (dr["SessionId"].ToString()) : item.SessionId;
                    item.LoggedInDateTime = ar.Contains("LoggedInDateTime") ? (dr["LoggedInDateTime"].Equals(System.DBNull.Value) ? item.LoggedInDateTime : DateTime.Parse(dr["LoggedInDateTime"].ToString())) : item.LoggedInDateTime;
                    item.Deleted = ar.Contains("Deleted") ? (dr["Deleted"].ToString()) : item.Deleted;
                    item.CreatedById = ar.Contains("CreatedById") ? (dr["CreatedById"].Equals(System.DBNull.Value) ? item.CreatedById : long.Parse(dr["CreatedById"].ToString())) : item.CreatedById;
                    item.CreatedDate = ar.Contains("CreatedDate") ? (dr["CreatedDate"].Equals(System.DBNull.Value) ? item.CreatedDate : DateTime.Parse(dr["CreatedDate"].ToString())) : item.CreatedDate;
                    item.UpdatedById = ar.Contains("UpdatedById") ? (dr["UpdatedById"].Equals(System.DBNull.Value) ? item.UpdatedById : long.Parse(dr["UpdatedById"].ToString())) : item.UpdatedById;
                    item.UpdatedDate = ar.Contains("UpdatedDate") ? (dr["UpdatedDate"].Equals(System.DBNull.Value) ? item.UpdatedDate : DateTime.Parse(dr["UpdatedDate"].ToString())) : item.UpdatedDate;
                    item.PersonId = ar.Contains("PersonId") ? (dr["PersonId"].Equals(System.DBNull.Value) ? item.PersonId : long.Parse(dr["PersonId"].ToString())) : item.PersonId;
                    item.UserTypeId = ar.Contains("UserTypeId") ? (dr["UserTypeId"].Equals(System.DBNull.Value) ? Item.UserTypeId : long.Parse(dr["UserTypeId"].ToString())) : item.UserTypeId;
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
                case LoadOption.ByPersonIdForSessionVars:
                    return getByPersonIdForSessionVarsCmd(lOption);
                				case LoadOption.LoadByPersonId:
					return getLoadByPersonIdCmd(lOption);

					//LoadCase Next
                default:
                    return null;
            }
        }

        private SqlCommand getLoadByIdCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetUsers");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@UsersId", SqlDbType.Int);
                param2.Value = this.Item.UsersId;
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
                SqlCommand cmd = new SqlCommand("spGetUsers");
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

        
		private SqlCommand getByPersonIdForSessionVarsCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetUsers");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@PersonId", SqlDbType.Int);
				param2.Value = Item.@PersonId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getByPersonIdForSessionVarsCmd");
				throw ce;
			}
		}

			
		private SqlCommand getLoadByPersonIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetUsers");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@PersonId", SqlDbType.Int);
				param2.Value = this.Item.PersonId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getLoadByPersonIdCmd");
				throw ce;
			}
		}

			//LoadCommand Next


        #endregion

        #region save code
        public void Save(UsersItem.SaveOption sOption)
        {
            try
            {
                foreach (UsersItem item in this)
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
