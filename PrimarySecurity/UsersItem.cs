using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web;
using System.Net;
namespace PrimarySecurity
{
    public class UsersItem : PrimaryItem
    {
        #region private variables
        private long _lngUsersId;
        private string _strUsername;
        private string _strPassword;
        private string _strSessionId;
        private DateTime _dtLoggedInDateTime;
        private string _strDeleted;
        private long _lngCreatedById;
        private DateTime _dtCreatedDate;
        private long _lngUpdatedById;
        private DateTime _dtUpdatedDate;
        private long _lngPersonId;
		private long _lngUserTypeId;
		//PrivateVariables Next


        #endregion

        #region public properties
        public long UsersId
        {
            get { return _lngUsersId; }
            set { _lngUsersId = value; }
        }
        public string Username
        {
            get { return _strUsername; }
            set { _strUsername = value; }
        }
        public string Password
        {
            get { return _strPassword; }
            set { _strPassword = value; }
        }
        public string SessionId
        {
            get { return _strSessionId; }
            set { _strSessionId = value; }
        }
        public DateTime LoggedInDateTime
        {
            get { return _dtLoggedInDateTime; }
            set { _dtLoggedInDateTime = value; }
        }
        public string Deleted
        {
            get { return _strDeleted; }
            set { _strDeleted = value; }
        }
        public long CreatedById
        {
            get { return _lngCreatedById; }
            set { _lngCreatedById = value; }
        }
        public DateTime CreatedDate
        {
            get { return _dtCreatedDate; }
            set { _dtCreatedDate = value; }
        }
        public long UpdatedById
        {
            get { return _lngUpdatedById; }
            set { _lngUpdatedById = value; }
        }
        public DateTime UpdatedDate
        {
            get { return _dtUpdatedDate; }
            set { _dtUpdatedDate = value; }
        }
        public long PersonId
		{
			get { return _lngPersonId; }
			set { _lngPersonId=value; }
		}
		public long UserTypeId
		{
			get { return _lngUserTypeId; }
			set { _lngUserTypeId=value; }
		}
		//PublicProperties Next
        #endregion

        #region public enums
        public enum SaveOption
        {
            SaveRow = 1,
            DeleteRow = 2,
            ChangePassword=3
            //SaveOption Next
        }
        public enum LoadOption
        {
            LoadAll = 1,
            LoadWithNoneSelected = 2,
            LoadById = 3,
            ByUsername = 4,
			ByPersonIdForSessionVars = 5,
            LoadBySessionId = 6,
			ByPersonId = 7,
            ByUserNameForWebsite = 8
            //LoadOption Next
        }
        #endregion

        #region constructors
        public UsersItem()
        {
            base.ClassName = "UsersItem";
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
                        this.UsersId = SaveItem(cmd, true);
                        break;

                    case SaveOption.DeleteRow:
                        SqlCommand cmdDelete = getDeleteRowCmd(sOption);
                        this.UsersId = SaveItem(cmdDelete, true);
                        break;
                    case SaveOption.ChangePassword:
                        SqlCommand cmdChangePassword = getChangePasswordCmd(sOption);
                        this.UsersId = SaveItem(cmdChangePassword, true);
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
                        this.UsersId = SaveItem(cnn, cmd, true);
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
                SqlCommand cmd = new SqlCommand("spSetUsers");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@UsersId", SqlDbType.Int);
                param2.Value = this.@UsersId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@Username", SqlDbType.VarChar);
                param3.Value = this.@Username;
                cmd.Parameters.Add(param3);

                SqlParameter param4 = new SqlParameter("@Password", SqlDbType.VarChar);
                param4.Value = this.@Password;
                cmd.Parameters.Add(param4);

                SqlParameter param5 = new SqlParameter("@SessionId", SqlDbType.VarChar);
                param5.Value = this.@SessionId;
                cmd.Parameters.Add(param5);

                SqlParameter param6 = new SqlParameter("@LoggedInDateTime", SqlDbType.DateTime);
                param6.Value = this.@LoggedInDateTime.Equals(DateTime.Parse("1/1/0001")) ? DateTime.Parse("1/1/1900") : this.LoggedInDateTime;
                cmd.Parameters.Add(param6);

                SqlParameter param7 = new SqlParameter("@Deleted", SqlDbType.VarChar);
                param7.Value = this.@Deleted;
                cmd.Parameters.Add(param7);

                SqlParameter param8 = new SqlParameter("@CreatedById", SqlDbType.Int);
                param8.Value = this.@CreatedById;
                cmd.Parameters.Add(param8);

                SqlParameter param9 = new SqlParameter("@CreatedDate", SqlDbType.DateTime);
                param9.Value = this.@CreatedDate.Equals(DateTime.Parse("1/1/0001")) ? DateTime.Parse("1/1/1900") : this.CreatedDate;
                cmd.Parameters.Add(param9);

                SqlParameter param10 = new SqlParameter("@UpdatedById", SqlDbType.Int);
                param10.Value = this.@UpdatedById;
                cmd.Parameters.Add(param10);

                SqlParameter param11 = new SqlParameter("@UpdatedDate", SqlDbType.DateTime);
                param11.Value = this.@UpdatedDate.Equals(DateTime.Parse("1/1/0001")) ? DateTime.Parse("1/1/1900") : this.UpdatedDate;
                cmd.Parameters.Add(param11);

                
				SqlParameter param12 = new SqlParameter("@PersonId", SqlDbType.Int);
				param12.Value = this.@PersonId;
				cmd.Parameters.Add(param12);

				
				SqlParameter param13 = new SqlParameter("@UserTypeId", SqlDbType.Int);
				param13.Value = this.@UserTypeId;
				cmd.Parameters.Add(param13);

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
                SqlCommand cmd = new SqlCommand("spSetUsers");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@UsersId", SqlDbType.Int);
                param2.Value = this.UsersId;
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
        private SqlCommand getChangePasswordCmd(SaveOption sOption) {
          try {
            SqlCommand cmd = new SqlCommand("spSetUsers");
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
            param1.Value = sOption;
            cmd.Parameters.Add(param1);

            SqlParameter param2 = new SqlParameter("@PersonId", SqlDbType.Int);
            param2.Value = this.PersonId;
            cmd.Parameters.Add(param2);

            SqlParameter param3 = new SqlParameter("@Password", SqlDbType.VarChar);
            param3.Value = this.Password;
            cmd.Parameters.Add(param3);

            SqlParameter param4 = new SqlParameter("@UsersId", SqlDbType.Int);
            param4.Value = this.UsersId;
            cmd.Parameters.Add(param4);

            SqlParameter paramIdentityValue = new SqlParameter("@IdentityValue", SqlDbType.Int, 0, ParameterDirection.Output, false, 0, 0, "", DataRowVersion.Default, null);
            cmd.Parameters.Add(paramIdentityValue);

            return cmd;
          }
          catch (Exception ex) {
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
                    this.UsersId = ar.Contains("UsersId") ? (dr["UsersId"].Equals(System.DBNull.Value) ? this.UsersId : long.Parse(dr["UsersId"].ToString())) : this.UsersId;
                    this.Username = ar.Contains("Username") ? (dr["Username"].ToString()) : this.Username;
                    this.Password = ar.Contains("Password") ? (dr["Password"].ToString()) : this.Password;
                    this.SessionId = ar.Contains("SessionId") ? (dr["SessionId"].ToString()) : this.SessionId;
                    this.LoggedInDateTime = ar.Contains("LoggedInDateTime") ? (dr["LoggedInDateTime"].Equals(System.DBNull.Value) ? this.LoggedInDateTime : DateTime.Parse(dr["LoggedInDateTime"].ToString())) : this.LoggedInDateTime;
                    this.Deleted = ar.Contains("Deleted") ? (dr["Deleted"].ToString()) : this.Deleted;
                    this.CreatedById = ar.Contains("CreatedById") ? (dr["CreatedById"].Equals(System.DBNull.Value) ? this.CreatedById : long.Parse(dr["CreatedById"].ToString())) : this.CreatedById;
                    this.CreatedDate = ar.Contains("CreatedDate") ? (dr["CreatedDate"].Equals(System.DBNull.Value) ? this.CreatedDate : DateTime.Parse(dr["CreatedDate"].ToString())) : this.CreatedDate;
                    this.UpdatedById = ar.Contains("UpdatedById") ? (dr["UpdatedById"].Equals(System.DBNull.Value) ? this.UpdatedById : long.Parse(dr["UpdatedById"].ToString())) : this.UpdatedById;
                    this.UpdatedDate = ar.Contains("UpdatedDate") ? (dr["UpdatedDate"].Equals(System.DBNull.Value) ? this.UpdatedDate : DateTime.Parse(dr["UpdatedDate"].ToString())) : this.UpdatedDate;
                    this.PersonId = ar.Contains("PersonId") ? (dr["PersonId"].Equals(System.DBNull.Value) ? this.PersonId : long.Parse(dr["PersonId"].ToString())) : this.PersonId;
                    this.UserTypeId = ar.Contains("UserTypeId") ? (dr["UserTypeId"].Equals(System.DBNull.Value) ? this.UserTypeId : long.Parse(dr["UserTypeId"].ToString())) : this.UserTypeId;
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

                case LoadOption.ByUsername:
                    return getByUsernameCmd(lOption);
                case LoadOption.LoadBySessionId:
                    return getLoadBySessionIdCmd(lOption);

                case LoadOption.ByPersonId:
					return getByPersonIdCmd(lOption);
                case LoadOption.ByUserNameForWebsite:
                    return getByUserNameForWebsiteCmd(lOption);

                    //                case LoadOption.LoadByPersonId:
                    //return getLoadByPersonIdCmd(lOption);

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
                param2.Value = this.UsersId;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }
        private SqlCommand getLoadBySessionIdCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetUsers");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SessionId", SqlDbType.VarChar);
                param2.Value = this.SessionId;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }


        private SqlCommand getByUsernameCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetUsers");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@Username", SqlDbType.VarChar);
                param2.Value = this.@Username;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (CaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                CaughtException ce = new CaughtException(ex, this, "getByUsernameCmd");
                throw ce;
            }
        }

        
		private SqlCommand getByPersonIdForSeesionVarsCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetUsers");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@PersonId", SqlDbType.Int);
				param2.Value = this.@PersonId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getByPersonIdForSeesionVarsCmd");
				throw ce;
			}
		}

			
		private SqlCommand getByPersonIdCmd(LoadOption lOption)
		{
			try
			{
				SqlCommand cmd = new SqlCommand("spGetUsers");
				cmd.CommandType = CommandType.StoredProcedure;

				SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
				param1.Value = lOption;
				cmd.Parameters.Add(param1);

				SqlParameter param2 = new SqlParameter("@PersonId", SqlDbType.Int);
				param2.Value = this.@PersonId;
				cmd.Parameters.Add(param2);

				return cmd;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex, this, "getByPersonIdCmd");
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
				param2.Value = this.@PersonId;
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

        private SqlCommand getByUserNameForWebsiteCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetUsers");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@Username", SqlDbType.VarChar);
                param2.Value = this.@Username;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (CaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                CaughtException ce = new CaughtException(ex, this, "getByUsernameCmd");
                throw ce;
            }
        }
			//LoadCommand Next




        #endregion

        public void Touch()
        {
            Touch(this);
        }
        public void Touch(UsersItem uitem)
        {
            try
            {
                uitem.SessionId = HttpContext.Current.Session.SessionID;
                uitem.LoggedInDateTime = System.DateTime.Now;
                uitem.Save(UsersItem.SaveOption.SaveRow);
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }
    } 
}
