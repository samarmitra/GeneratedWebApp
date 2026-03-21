using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;

namespace PrimarySecurity
{
    public class SecFunctionGroupItem : PrimaryItem
    {
        #region private variables
        private long _lngSecFunctionGroupId;
        private long _lngSecFunctionId;
        private long _lngSecGroupId;
        private string _strDeleted;
        private long _lngCreatedById;
        private DateTime _dtCreatedDate;
        private long _lngUpdatedById;
        private DateTime _dtUpdatedDate;
        //PrivateVariables Next
        #endregion

        #region public properties
        public long SecFunctionGroupId
        {
            get { return _lngSecFunctionGroupId; }
            set { _lngSecFunctionGroupId = value; }
        }
        public long SecFunctionId
        {
            get { return _lngSecFunctionId; }
            set { _lngSecFunctionId = value; }
        }
        public long SecGroupId
        {
            get { return _lngSecGroupId; }
            set { _lngSecGroupId = value; }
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
        //PublicProperties Next
        #endregion

        #region public enums
        public enum SaveOption
        {
            SaveRow = 1,
            DeleteRow = 2,
            DeleteRowBySecGroupId = 3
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
        public SecFunctionGroupItem()
        {
            base.ClassName = "SecFunctionGroupItem";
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
                        this.SecFunctionGroupId = SaveItem(cmd, true);
                        break;

                    case SaveOption.DeleteRow:
                        SqlCommand cmdDelete = getDeleteRowCmd(sOption);
                        this.SecFunctionGroupId = SaveItem(cmdDelete, true);
                        break;

                    case SaveOption.DeleteRowBySecGroupId:
                        SqlCommand cmd1 = getDeleteRowBySecGroupIdCmd(sOption);
                        this.SecFunctionGroupId = SaveItem(cmd1, true);
                        break;

                    //LoadCase Next1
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

                    case SaveOption.DeleteRow:
                        SqlCommand cmdDeleteBySecFunctionGroupId = getDeleteBySecFunctionGroupIdCmd(sOption);
                        SaveItem(cmdDeleteBySecFunctionGroupId, false);
                        break;

                    //LoadCase Next2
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
                        this.SecFunctionGroupId = SaveItem(cnn, cmd, true);
                        break;

                    case SaveOption.DeleteRow:
                        SqlCommand cmdDeleteBySecFunctionGroupId = getDeleteBySecFunctionGroupIdCmd(sOption);
                        SaveItem(cmdDeleteBySecFunctionGroupId, false);
                        break;

                    //LoadCase Next3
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
                SqlCommand cmd = new SqlCommand("spSetSecFunctionGroup");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
                param2.Value = this.@SecFunctionGroupId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@SecFunctionId", SqlDbType.Int);
                param3.Value = this.@SecFunctionId;
                cmd.Parameters.Add(param3);

                SqlParameter param4 = new SqlParameter("@SecGroupId", SqlDbType.Int);
                param4.Value = this.@SecGroupId;
                cmd.Parameters.Add(param4);

                SqlParameter param5 = new SqlParameter("@Deleted", SqlDbType.VarChar);
                param5.Value = this.@Deleted;
                cmd.Parameters.Add(param5);

                SqlParameter param6 = new SqlParameter("@CreatedById", SqlDbType.Int);
                param6.Value = this.@CreatedById;
                cmd.Parameters.Add(param6);

                SqlParameter param7 = new SqlParameter("@CreatedDate", SqlDbType.DateTime);
                param7.Value = this.@CreatedDate.Equals(DateTime.Parse("1/1/0001")) ? DateTime.Parse("1/1/1900") : this.CreatedDate;
                cmd.Parameters.Add(param7);

                SqlParameter param8 = new SqlParameter("@UpdatedById", SqlDbType.Int);
                param8.Value = this.@UpdatedById;
                cmd.Parameters.Add(param8);

                SqlParameter param9 = new SqlParameter("@UpdatedDate", SqlDbType.DateTime);
                param9.Value = this.@UpdatedDate.Equals(DateTime.Parse("1/1/0001")) ? DateTime.Parse("1/1/1900") : this.UpdatedDate;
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
                SqlCommand cmd = new SqlCommand("spSetSecFunctionGroup");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
                param2.Value = this.SecFunctionGroupId;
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


        private SqlCommand getDeleteBySecFunctionGroupIdCmd(SaveOption sOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spSetSecFunctionGroup");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
                param2.Value = this.SecFunctionGroupId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
                param3.Value = -2;
                cmd.Parameters.Add(param3);

                return cmd;
            }
            catch (CaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                CaughtException ce = new CaughtException(ex, this, "getDeleteBySecFunctionGroupIdCmd");
                throw ce;
            }
        }
        private SqlCommand getDeleteRowBySecGroupIdCmd(SaveOption sOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spSetSecFunctionGroup");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
                param2.Value = this.SecFunctionGroupId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@SecGroupId", SqlDbType.Int);
                param3.Value = this.SecGroupId;
                cmd.Parameters.Add(param3);

                SqlParameter paramIdentityValue = new SqlParameter("@IdentityValue", SqlDbType.Int, 0, ParameterDirection.Output, false, 0, 0, "", DataRowVersion.Default, null);
                cmd.Parameters.Add(paramIdentityValue);

                return cmd;
            }
            catch (CaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                CaughtException ce = new CaughtException(ex, this, "getDeleteRowBySecGroupIdCmd");
                throw ce;
            }
        }
        //LoadCommand Next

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
                    this.SecFunctionGroupId = ar.Contains("SecFunctionGroupId") ? (dr["SecFunctionGroupId"].Equals(System.DBNull.Value) ? this.SecFunctionGroupId : long.Parse(dr["SecFunctionGroupId"].ToString())) : this.SecFunctionGroupId;
                    this.SecFunctionId = ar.Contains("SecFunctionId") ? (dr["SecFunctionId"].Equals(System.DBNull.Value) ? this.SecFunctionId : long.Parse(dr["SecFunctionId"].ToString())) : this.SecFunctionId;
                    this.SecGroupId = ar.Contains("SecGroupId") ? (dr["SecGroupId"].Equals(System.DBNull.Value) ? this.SecGroupId : long.Parse(dr["SecGroupId"].ToString())) : this.SecGroupId;
                    this.Deleted = ar.Contains("Deleted") ? (dr["Deleted"].ToString()) : this.Deleted;
                    this.CreatedById = ar.Contains("CreatedById") ? (dr["CreatedById"].Equals(System.DBNull.Value) ? this.CreatedById : long.Parse(dr["CreatedById"].ToString())) : this.CreatedById;
                    this.CreatedDate = ar.Contains("CreatedDate") ? (dr["CreatedDate"].Equals(System.DBNull.Value) ? this.CreatedDate : DateTime.Parse(dr["CreatedDate"].ToString())) : this.CreatedDate;
                    this.UpdatedById = ar.Contains("UpdatedById") ? (dr["UpdatedById"].Equals(System.DBNull.Value) ? this.UpdatedById : long.Parse(dr["UpdatedById"].ToString())) : this.UpdatedById;
                    this.UpdatedDate = ar.Contains("UpdatedDate") ? (dr["UpdatedDate"].Equals(System.DBNull.Value) ? this.UpdatedDate : DateTime.Parse(dr["UpdatedDate"].ToString())) : this.UpdatedDate;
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
                SqlCommand cmd = new SqlCommand("spGetSecFunctionGroup");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@SecFunctionGroupId", SqlDbType.Int);
                param2.Value = this.SecFunctionGroupId;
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
}
