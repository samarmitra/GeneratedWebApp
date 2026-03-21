using System;
using System.Data;
using System.Data.SqlClient;

namespace GSACaughtException
{
    public class ErrorLogList : PrimaryList
    {
        #region private variables
        private ErrorLogItem _errItem;
        #endregion

        #region public properties
        public ErrorLogItem Item
        {
            set { this._errItem = value; }
            get { return this._errItem; }
        }
        #endregion

        #region public enums
        public enum LoadOption
        {
            LoadAll = 1,
            LoadWithNoneSelected = 2,
            LoadById = 3,
            LoadActive = 4
            //LoadOption Next
        }
        #endregion

        #region constructors
        public ErrorLogList()
        {
            base.ClassName = "ErrorLogList";
            this._errItem = new ErrorLogItem();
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
        //public SqlDataSource GetSqlDataSource(Object lOption)
        //{
        //    SqlDataSource sqlSource = new SqlDataSource();
        //    AppSettings app = new AppSettings();
        //    app.LoadSettings();
        //    sqlSource.ConnectionString = app.DBCnnString;
        //    sqlSource.SelectCommandType = SqlDataSourceCommandType.Text;
        //    sqlSource.SelectCommand = "exec spGetErrorLog " + Convert.ToString((int)lOption);
        //    return sqlSource;
        //}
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
                ErrorLogItem item;

                while (dr.Read())
                {
                    item = new ErrorLogItem();
                    item.ErrorLogId = dr["ErrorLogId"].Equals(System.DBNull.Value) ? item.ErrorLogId : long.Parse(dr["ErrorLogId"].ToString());
                    item.ApplicationId = dr["ApplicationId"].Equals(System.DBNull.Value) ? item.ApplicationId : long.Parse(dr["ApplicationId"].ToString());
                    item.ErrorMsg = dr["ErrorMsg"].ToString();
                    item.InsertDateTime = dr["InsertDateTime"].Equals(System.DBNull.Value) ? item.InsertDateTime : DateTime.Parse(dr["InsertDateTime"].ToString());
                    item.MethodName = dr["MethodName"].ToString();
                    item.ClientPCId = dr["ClientPCId"].ToString();
                    item.StackTrace = dr["StackTrace"].ToString();
                    item.Severity = dr["Severity"].Equals(System.DBNull.Value) ? item.Severity : long.Parse(dr["Severity"].ToString());
                    item.Active = dr["Active"].Equals(System.DBNull.Value) ? item.Active : long.Parse(dr["Active"].ToString());
                    //DataReader NextItem
                    base.Add(item);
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
                case LoadOption.LoadAll:
                    return getLoadAllCmd(lOption);
                case LoadOption.LoadWithNoneSelected:
                    return getLoadAllCmd(lOption);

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
                param2.Value = this.Item.ErrorLogId;
                cmd.Parameters.Add(param2);

                return cmd;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "getLoadByIdCmd");
                throw ce;
            }
        }

        private SqlCommand getLoadAllCmd(LoadOption lOption)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("spGetErrorLog");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                return cmd;
            }
            catch (GSACaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "getLoadAllCmd");
                throw ce;
            }
        }

        //LoadCommand Next
        #endregion

        #region save code
        public void Save(ErrorLogItem.SaveOption sOption)
        {
            try
            {
                foreach (ErrorLogItem item in this)
                {
                    item.Save(sOption);
                }
            }
            catch (Exception ex)
            {
                GSACaughtException ce = new GSACaughtException(ex, this, "Save()");
                throw ce;
            }
        }
        #endregion
    }
}