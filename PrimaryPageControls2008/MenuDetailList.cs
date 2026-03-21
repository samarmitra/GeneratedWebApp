using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Web.UI.WebControls;

public class MenuDetailList : PrimaryList
{
    #region private variables
    private MenuDetailItem _menItem;
    #endregion

    #region public properties
    public MenuDetailItem Item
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
        LoadActive = 4,
        LoadByMenuId = 5,
        LoadByParentMenuDetailId = 6,
        LoadByMenu = 7,
        LoadForWizard = 8
        //LoadOption Next
    }
    #endregion

    #region constructors
    public MenuDetailList()
    {
        base.ClassName = "MenuDetailList";
        this._menItem = new MenuDetailItem();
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
        sqlSource.SelectCommand = "exec spGetMenuDetail " + Convert.ToString((int)lOption);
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
            MenuDetailItem item;
            string n = "";
            while (dr.Read())
            {
                System.Collections.ArrayList ar = GetColumnList(dr);
                item = new MenuDetailItem();
                item.MenuDetailId = ar.Contains("MenuDetailId") ? (dr["MenuDetailId"].Equals(System.DBNull.Value) ? item.MenuDetailId : long.Parse(dr["MenuDetailId"].ToString())) : item.MenuDetailId;
                item.MenuId = ar.Contains("MenuId") ? (dr["MenuId"].Equals(System.DBNull.Value) ? item.MenuId : long.Parse(dr["MenuId"].ToString())) : item.MenuId;
                item.ParentMenuDetailId = ar.Contains("ParentMenuDetailId") ? (dr["ParentMenuDetailId"].Equals(System.DBNull.Value) ? item.ParentMenuDetailId : long.Parse(dr["ParentMenuDetailId"].ToString())) : item.ParentMenuDetailId;
                item.SortOrder = ar.Contains("SortOrder") ? (dr["SortOrder"].Equals(System.DBNull.Value) ? item.SortOrder : long.Parse(dr["SortOrder"].ToString())) : item.SortOrder;
                item.Text = ar.Contains("Text") ? (dr["Text"].ToString()) : item.Text;
                item.Onclick = ar.Contains("Onclick") ? (dr["Onclick"].ToString()) : item.Onclick;
                item.Image = ar.Contains("Image") ? (dr["Image"].ToString()) : item.Image;
                item.Description = ar.Contains("Description") ? (dr["Description"].ToString()) : item.Description;
                item.CodedInstructions = ar.Contains("CodedInstructions") ? (dr["CodedInstructions"].ToString()) : item.CodedInstructions;
                item.Active = ar.Contains("Active") ? (dr["Active"].Equals(System.DBNull.Value) ? item.Active : dr["Active"].Equals(true)) : item.Active;
                    
                //item.Active = ar.Contains("Active") ? (dr["Active"].Equals(System.DBNull.Value) ? item.Active : dr["Active"].Equals(1)) : item.Active;
                item.Menu = ar.Contains("Menu") ? (dr["Menu"].ToString()) : item.Menu;
                item.Required = ar.Contains("Required") ? (dr["Required"].Equals(System.DBNull.Value) ? item.Required : dr["Required"].Equals(true)) : item.Required;
                item.AppWizComplete = ar.Contains("AppWizComplete") ? long.Parse(dr["AppWizComplete"].ToString()) : item.AppWizComplete;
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
            case LoadOption.LoadByParentMenuDetailId:
                return getLoadByParentMenuDetailIdCmd(lOption);
            case LoadOption.LoadByMenuId:
                return getLoadByMenuIdCmd(lOption);
            case LoadOption.LoadByMenu:
                return getLoadByMenuCmd(lOption);

            case LoadOption.LoadForWizard:
                return getLoadForWizardCmd(lOption);

            //LoadCase Next
            default:
                return null;
        }
    }
    private SqlCommand getLoadByIdCmd(LoadOption lOption)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("spGetMenuDetail");
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
            param1.Value = lOption;
            cmd.Parameters.Add(param1);

            SqlParameter param2 = new SqlParameter("@MenuDetailId", SqlDbType.Int);
            param2.Value = this.Item.MenuDetailId;
            cmd.Parameters.Add(param2);

            return cmd;
        }
        catch (Exception ex)
        {
            GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            throw ce;
        }
    }
    private SqlCommand getLoadByMenuCmd(LoadOption lOption)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("spGetMenuDetail");
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
            param1.Value = lOption;
            cmd.Parameters.Add(param1);

            SqlParameter param2 = new SqlParameter("@Menu", SqlDbType.VarChar);
            param2.Value = this.Item.Menu;
            cmd.Parameters.Add(param2);

            SqlParameter param4 = new SqlParameter("@PersonId", SqlDbType.Int);
            param4.Value = this.Item.PersonId;
            cmd.Parameters.Add(param4);

            return cmd;
        }
        catch (Exception ex)
        {
            GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            throw ce;
        }
    }

    private SqlCommand getLoadByMenuIdCmd(LoadOption lOption)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("spGetMenuDetail");
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
            param1.Value = lOption;
            cmd.Parameters.Add(param1);

            SqlParameter param2 = new SqlParameter("@MenuId", SqlDbType.Int);
            param2.Value = this.Item.MenuId;
            cmd.Parameters.Add(param2);

            SqlParameter param3 = new SqlParameter("@Active", SqlDbType.Bit);
            param3.Value = this.Item.Active;
            cmd.Parameters.Add(param3);

            return cmd;
        }
        catch (Exception ex)
        {
            GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            throw ce;
        }
    }

    private SqlCommand getLoadByParentMenuDetailIdCmd(LoadOption lOption)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("spGetMenuDetail");
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
            param1.Value = lOption;
            cmd.Parameters.Add(param1);

            SqlParameter param2 = new SqlParameter("@ParentMenuDetailId", SqlDbType.Int);
            param2.Value = this.Item.ParentMenuDetailId;
            cmd.Parameters.Add(param2);

            SqlParameter param3 = new SqlParameter("@Active", SqlDbType.Bit);
            param3.Value = this.Item.Active;
            cmd.Parameters.Add(param3);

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
            SqlCommand cmd = new SqlCommand("spGetMenuDetail");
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

    private SqlCommand getLoadForWizardCmd(LoadOption lOption)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("spGetMenuDetail");
            cmd.CommandType = CommandType.StoredProcedure;

            
            SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
            param1.Value = lOption;
            cmd.Parameters.Add(param1);

            SqlParameter param2 = new SqlParameter("@AccountId", SqlDbType.Int);
            param2.Value = this.Item.AccountId;
            cmd.Parameters.Add(param2);

            SqlParameter param3 = new SqlParameter("@ApplicationId", SqlDbType.Int);
            param3.Value = this.Item.ApplicationId;
            cmd.Parameters.Add(param3);

            SqlParameter param4 = new SqlParameter("@DepartmentId", SqlDbType.Int);
            param4.Value = this.Item.DepartmentId;
            cmd.Parameters.Add(param4);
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
    public void Save(MenuDetailItem.SaveOption sOption)
    {
        try
        {
            foreach (MenuDetailItem item in this)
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
