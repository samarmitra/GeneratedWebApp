using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web.UI.WebControls;

public class MenuList : PrimaryList
{
    #region private variables
    private MenuItem _menItem;
    #endregion

    #region public properties
    public MenuItem Item
    {
        set { this._menItem = value; }
        get { return this._menItem; }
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
    public MenuList()
    {
        base.ClassName = "MenuList";
        this._menItem = new MenuItem();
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
    public SqlDataSource GetSqlDataSource(Object lOption)
    {
        SqlDataSource sqlSource = new SqlDataSource();
        AppSettings app = new AppSettings();
        app.LoadSettings();
        sqlSource.ConnectionString = app.DBCnnString;
        sqlSource.SelectCommandType = SqlDataSourceCommandType.Text;
        sqlSource.SelectCommand = "exec spGetMenu " + Convert.ToString((int)lOption);
        return sqlSource;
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
            MenuItem item;

            while (dr.Read())
            {
                System.Collections.ArrayList ar = GetColumnList(dr);
                item = new MenuItem();
                item.MenuId = ar.Contains("MenuId") ? (dr["MenuId"].Equals(System.DBNull.Value) ? item.MenuId : long.Parse(dr["MenuId"].ToString())) : item.MenuId;
                item.Menu = ar.Contains("Menu") ? (dr["Menu"].ToString()) : item.Menu;
                item.Description = ar.Contains("Description") ? (dr["Description"].ToString()) : item.Description;
                item.SortOrder = ar.Contains("SortOrder") ? (dr["SortOrder"].Equals(System.DBNull.Value) ? item.SortOrder : long.Parse(dr["SortOrder"].ToString())) : item.SortOrder;
                item.Active = ar.Contains("Active") ? (dr["Active"].Equals(System.DBNull.Value) ? item.Active : dr["Active"].Equals(1)) : item.Active;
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
            param2.Value = this.Item.MenuId;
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
            SqlCommand cmd = new SqlCommand("spGetMenu");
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

    //LoadCommand Next
    #endregion

    #region save code
    public void Save(MenuItem.SaveOption sOption)
    {
        try
        {
            foreach (MenuItem item in this)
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
