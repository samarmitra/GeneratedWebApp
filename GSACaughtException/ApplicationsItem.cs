using System;
using System.Data;
using System.Data.SqlClient;

namespace GSACaughtException
{
    public class ApplicationsItem : PrimaryItem
    {
        #region private variables
        private long _lngApplicationsId;
        private string _strApplicationName;
        private string _strNotes;
        private long _lngGlobalSeverity;
        private long _lngActive;
        //PrivateVariables Next
        #endregion

        #region public properties
        public long ApplicationsId
        {
            get { return _lngApplicationsId; }
            set { _lngApplicationsId = value; }
        }
        public string ApplicationName
        {
            get { return _strApplicationName; }
            set { _strApplicationName = value; }
        }
        public string Notes
        {
            get { return _strNotes; }
            set { _strNotes = value; }
        }
        public long GlobalSeverity
        {
            get { return _lngGlobalSeverity; }
            set { _lngGlobalSeverity = value; }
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
            LoadById = 3,
            LoadById_AppName = 5
            //LoadOption Next
        }
        #endregion

        #region constructors
        public ApplicationsItem()
        {
            base.ClassName = "ApplicationsItem";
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
                        this.ApplicationsId = SaveItem(cmd, true);
                        break;

                    case SaveOption.DeleteRow:
                        SqlCommand cmdDelete = getDeleteRowCmd(sOption);
                        this.ApplicationsId = SaveItem(cmdDelete, true);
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
                        this.ApplicationsId = SaveItem(cnn, cmd, true);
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
                SqlCommand cmd = new SqlCommand("spSetApplications");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@ApplicationsId", SqlDbType.Int);
                param2.Value = this.@ApplicationsId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@ApplicationName", SqlDbType.VarChar);
                param3.Value = this.@ApplicationName;
                cmd.Parameters.Add(param3);

                SqlParameter param4 = new SqlParameter("@Notes", SqlDbType.VarChar);
                param4.Value = this.@Notes;
                cmd.Parameters.Add(param4);

                SqlParameter param5 = new SqlParameter("@GlobalSeverity", SqlDbType.Int);
                param5.Value = this.@GlobalSeverity;
                cmd.Parameters.Add(param5);

                SqlParameter param6 = new SqlParameter("@Active", SqlDbType.Int);
                param6.Value = this.@Active;
                cmd.Parameters.Add(param6);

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
                SqlCommand cmd = new SqlCommand("spSetApplications");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@ApplicationsId", SqlDbType.Int);
                param2.Value = this.ApplicationsId;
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
                    this.ApplicationsId = dr["ApplicationsId"].Equals(System.DBNull.Value) ? this.ApplicationsId : long.Parse(dr["ApplicationsId"].ToString());
                    this.ApplicationName = dr["ApplicationName"].ToString();
                    this.Notes = dr["Notes"].ToString();
                    this.GlobalSeverity = dr["GlobalSeverity"].Equals(System.DBNull.Value) ? this.GlobalSeverity : long.Parse(dr["GlobalSeverity"].ToString());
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
                case LoadOption.LoadById_AppName:
                    return getLoadById_AppNameCmd(lOption);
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
                SqlCommand cmd = new SqlCommand("spGetApplications");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@ApplicationsId", SqlDbType.Int);
                param2.Value = this.ApplicationsId;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "getLoadByIdCmd");
                throw ce;
            }
        }
        private SqlCommand getLoadById_AppNameCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetApplications");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@ApplicationsId", SqlDbType.Int);
                param2.Value = this.ApplicationsId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@ApplicationName", SqlDbType.VarChar);
                param3.Value = this.ApplicationName;
                cmd.Parameters.Add(param3);

                return cmd;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "getLoadById_AppNameCmd");
                throw ce;
            }
        }
        //LoadCommand Next
        #endregion
    }
}