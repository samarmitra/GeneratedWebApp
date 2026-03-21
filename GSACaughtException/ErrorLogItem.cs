using System;
using System.Data;
using System.Data.SqlClient;

namespace GSACaughtException
{

    public class ErrorLogItem : PrimaryItem
    {
        #region private variables
        private long _lngErrorLogId;
        private long _lngApplicationId;
        private string _strApplicationName;
        private string _strErrorMsg;
        private DateTime _dtInsertDateTime;
        private string _strMethodName;
        private string _strClientPCId;
        private string _strStackTrace;
        private long _lngSeverity;
        private long _lngActive;
        //PrivateVariables Next
        #endregion

        #region public properties
        public long ErrorLogId
        {
            get { return _lngErrorLogId; }
            set { _lngErrorLogId = value; }
        }
        public long ApplicationId
        {
            get { return _lngApplicationId; }
            set { _lngApplicationId = value; }
        }
        public string ApplicationName
        {
            get { return _strApplicationName; }
            set { _strApplicationName = value; }
        }
        public string ErrorMsg
        {
            get { return _strErrorMsg; }
            set { _strErrorMsg = value; }
        }
        public DateTime InsertDateTime
        {
            get { return _dtInsertDateTime; }
            set { _dtInsertDateTime = value; }
        }
        public string MethodName
        {
            get { return _strMethodName; }
            set { _strMethodName = value; }
        }
        public string ClientPCId
        {
            get { return _strClientPCId; }
            set { _strClientPCId = value; }
        }
        public string StackTrace
        {
            get { return _strStackTrace; }
            set { _strStackTrace = value; }
        }
        public long Severity
        {
            get { return _lngSeverity; }
            set { _lngSeverity = value; }
        }
        public long Active
        {
            get { return _lngActive; }
            set { _lngActive = value; }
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
        public ErrorLogItem()
        {
            base.ClassName = "ErrorLogItem";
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
                        this.ErrorLogId = SaveItem(cmd, true);
                        break;

                    case SaveOption.DeleteRow:
                        SqlCommand cmdDelete = getDeleteRowCmd(sOption);
                        this.ErrorLogId = SaveItem(cmdDelete, true);
                        break;

                    //SaveCase Next1
                    default:
                        string msg = "Invalid SaveOption.";
                        GSACaughtException ce = new GSACaughtException(msg, this, "Save");
                        throw ce;
                }
            }
            catch (GSACaughtException ce)
            {
                ce.log(GSACaughtException.WriteLogOption.LogToFile);
                throw ce;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "Save");
                ce.log(GSACaughtException.WriteLogOption.LogToFile);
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
                        string msg = "Invalid SaveOption.";
                        GSACaughtException ce = new GSACaughtException(msg, this, "Save");
                        throw ce;
                }
            }
            catch (GSACaughtException ce)
            {
                ce.log(GSACaughtException.WriteLogOption.LogToFile);
                throw ce;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "Save");
                ce.log(GSACaughtException.WriteLogOption.LogToFile);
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
                        this.ErrorLogId = SaveItem(cnn, cmd, true);
                        break;

                    //SaveCase Next3
                    default:
                        string msg = "Invalid SaveOption.";
                        GSACaughtException ce = new GSACaughtException(msg, this, "Save");
                        throw ce;
                }
            }
            catch (GSACaughtException ce)
            {
                ce.log(GSACaughtException.WriteLogOption.LogToFile);
                throw ce;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "Save");
                ce.log(GSACaughtException.WriteLogOption.LogToFile);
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
                SqlCommand cmd = new SqlCommand("spSetErrorLog");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@ErrorLogId", SqlDbType.Int);
                param2.Value = this.@ErrorLogId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@ApplicationId", SqlDbType.Int);
                param3.Value = this.@ApplicationId;
                cmd.Parameters.Add(param3);

                SqlParameter param4 = new SqlParameter("@ErrorMsg", SqlDbType.VarChar);
                param4.Value = this.@ErrorMsg;
                cmd.Parameters.Add(param4);

                SqlParameter param5 = new SqlParameter("@InsertDateTime", SqlDbType.DateTime);
                param5.Value = this.@InsertDateTime.Equals(DateTime.Parse("1/1/0001")) ? DateTime.Parse("1/1/1900") : this.InsertDateTime;
                cmd.Parameters.Add(param5);

                SqlParameter param6 = new SqlParameter("@MethodName", SqlDbType.VarChar);
                param6.Value = this.@MethodName;
                cmd.Parameters.Add(param6);

                SqlParameter param7 = new SqlParameter("@ClientPCId", SqlDbType.VarChar);
                param7.Value = this.@ClientPCId;
                cmd.Parameters.Add(param7);

                SqlParameter param8 = new SqlParameter("@StackTrace", SqlDbType.VarChar);
                param8.Value = this.@StackTrace;
                cmd.Parameters.Add(param8);

                SqlParameter param9 = new SqlParameter("@Severity", SqlDbType.Int);
                param9.Value = this.@Severity;
                cmd.Parameters.Add(param9);

                SqlParameter param10 = new SqlParameter("@Active", SqlDbType.Int);
                param10.Value = this.@Active;
                cmd.Parameters.Add(param10);

                SqlParameter param11 = new SqlParameter("@ApplicationName", SqlDbType.VarChar);
                param11.Value = this.@ApplicationName;
                cmd.Parameters.Add(param11);

                //CmdParameters Next
                SqlParameter paramIdentityValue = new SqlParameter("@IdentityValue", SqlDbType.Int, 0, ParameterDirection.Output, false, 0, 0, "", DataRowVersion.Default, null);
                cmd.Parameters.Add(paramIdentityValue);

                return cmd;
            }
            catch (GSACaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "getSaveRowCmd");
                throw ce;
            }
        }

        private SqlCommand getDeleteRowCmd(SaveOption sOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spSetErrorLog");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@ErrorLogId", SqlDbType.Int);
                param2.Value = this.ErrorLogId;
                cmd.Parameters.Add(param2);

                SqlParameter paramIdentityValue = new SqlParameter("@IdentityValue", SqlDbType.Int, 0, ParameterDirection.Output, false, 0, 0, "", DataRowVersion.Default, null);
                cmd.Parameters.Add(paramIdentityValue);

                return cmd;
            }
            catch (GSACaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "getDeleteRowCmd");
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
                    this.Found = true;
                    this.ErrorLogId = dr["ErrorLogId"].Equals(System.DBNull.Value) ? this.ErrorLogId : long.Parse(dr["ErrorLogId"].ToString());
                    this.ApplicationId = dr["ApplicationId"].Equals(System.DBNull.Value) ? this.ApplicationId : long.Parse(dr["ApplicationId"].ToString());
                    this.ErrorMsg = dr["ErrorMsg"].ToString();
                    this.InsertDateTime = dr["InsertDateTime"].Equals(System.DBNull.Value) ? this.InsertDateTime : DateTime.Parse(dr["InsertDateTime"].ToString());
                    this.MethodName = dr["MethodName"].ToString();
                    this.ClientPCId = dr["ClientPCId"].ToString();
                    this.StackTrace = dr["StackTrace"].ToString();
                    this.Severity = dr["Severity"].Equals(System.DBNull.Value) ? this.Severity : long.Parse(dr["Severity"].ToString());
                    this.Active = dr["Active"].Equals(System.DBNull.Value) ? this.Active : long.Parse(dr["Active"].ToString());
                    //DataReader NextItem
                }

                dr.Close();
                dr = null;
                cnn.Close();
                cmd = null;
                cnn = null;
            }
            catch (GSACaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "Load");
                throw ce;
            }
        }

        private SqlCommand getLoadCmd(LoadOption lOption)
        {
            switch (lOption)
            {
                case LoadOption.LoadById:
                    return getLoadByIdCmd(lOption);

                //LoadCase Next
                default:
                    GSACaughtException ce = new GSACaughtException("Invalid Load Option", this, "getLoadCmd");
                    throw ce;
            }
        }

        private SqlCommand getLoadByIdCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetErrorLog");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@ErrorLogId", SqlDbType.Int);
                param2.Value = this.ErrorLogId;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "getLoadByIdCmd");
                throw ce;
            }
        }

        //LoadCommand Next
        #endregion
    }
}
