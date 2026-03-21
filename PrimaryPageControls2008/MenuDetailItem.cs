using System;
using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;
using System.Diagnostics;
namespace PrimaryPageControls2008
{
    public class MenuDetailItem : PrimaryItem
    {
        #region private variables
        private long _lngMenuDetailId;
        private long _lngMenuId;
        private long _lngParentMenuDetailId;
        private long _lngSortOrder;
        private string _strText;
        private string _strOnclick;
        private string _strImage;
        private string _strDescription;
        private string _strCodedInstructions;
        private bool _blnActive = true;
        private string _strMenu;
        private long _lngAccountId; //m.h. 10/12/09 for wizard
        private long _lngApplicationId;  //m.h 10/15/09 for wizard
        private long _lngDepartmentId;  //sbm 10/16/09 for wizard
        private bool _blnRequired = true;
        private long _lngAppWizComplete=0;
        private long _lngPersonId;
        //PrivateVariables Next

        #endregion

        #region public properties
        public long DepartmentId
        {
            get { return _lngDepartmentId; }
            set { _lngDepartmentId = value; }
        }

        public long ApplicationId
        {
            get { return _lngApplicationId; }
            set { _lngApplicationId = value; }
        }
        public long AccountId
        {
            get { return _lngAccountId; }
            set { _lngAccountId = value; }
        }
        public long MenuDetailId
        {
            get { return _lngMenuDetailId; }
            set { _lngMenuDetailId = value; }
        }
        public string Menu
        {
            get { return _strMenu; }
            set { _strMenu = value; }
        }
        public long MenuId
        {
            get { return _lngMenuId; }
            set { _lngMenuId = value; }
        }
        public long ParentMenuDetailId
        {
            get { return _lngParentMenuDetailId; }
            set { _lngParentMenuDetailId = value; }
        }
        public long SortOrder
        {
            get { return _lngSortOrder; }
            set { _lngSortOrder = value; }
        }
        public string Text
        {
            get { return _strText; }
            set { _strText = value; }
        }
        public string Onclick
        {
            get { return _strOnclick; }
            set { _strOnclick = value; }
        }
        public string Image
        {
            get { return _strImage; }
            set { _strImage = value; }
        }
        public string Description
        {
            get { return _strDescription; }
            set { _strDescription = value; }
        }
        public string CodedInstructions
        {
            get { return _strCodedInstructions; }
            set { _strCodedInstructions = value; }
        }
        public bool Active
        {
            get { return _blnActive; }
            set { _blnActive = value; }
        }
        public bool Required
        {
            get { return _blnRequired; }
            set { _blnRequired = value; }
        }
        public long AppWizComplete
        {
            get { return _lngAppWizComplete; }
            set { _lngAppWizComplete = value; }
        }
        public long PersonId
        {
            get { return _lngPersonId; }
            set { _lngPersonId = value; }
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
        public MenuDetailItem()
        {
            base.ClassName = "MenuDetailItem";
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
                        this.MenuDetailId = SaveItem(cmd, true);
                        break;

                    case SaveOption.DeleteRow:
                        SqlCommand cmdDelete = getDeleteRowCmd(sOption);
                        this.MenuDetailId = SaveItem(cmdDelete, true);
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
                        this.MenuDetailId = SaveItem(cnn, cmd, true);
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
                SqlCommand cmd = new SqlCommand("spSetMenuDetail");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@MenuDetailId", SqlDbType.Int);
                param2.Value = this.@MenuDetailId;
                cmd.Parameters.Add(param2);

                SqlParameter param3 = new SqlParameter("@MenuId", SqlDbType.Int);
                param3.Value = this.@MenuId;
                cmd.Parameters.Add(param3);

                SqlParameter param4 = new SqlParameter("@ParentMenuDetailId", SqlDbType.Int);
                param4.Value = this.@ParentMenuDetailId;
                cmd.Parameters.Add(param4);

                SqlParameter param5 = new SqlParameter("@SortOrder", SqlDbType.Int);
                param5.Value = this.@SortOrder;
                cmd.Parameters.Add(param5);

                SqlParameter param6 = new SqlParameter("@Text", SqlDbType.VarChar);
                param6.Value = this.@Text;
                cmd.Parameters.Add(param6);

                SqlParameter param7 = new SqlParameter("@Onclick", SqlDbType.VarChar);
                param7.Value = this.@Onclick;
                cmd.Parameters.Add(param7);

                SqlParameter param8 = new SqlParameter("@Image", SqlDbType.VarChar);
                param8.Value = this.@Image;
                cmd.Parameters.Add(param8);

                SqlParameter param9 = new SqlParameter("@Description", SqlDbType.VarChar);
                param9.Value = this.@Description;
                cmd.Parameters.Add(param9);

                SqlParameter param10 = new SqlParameter("@CodedInstructions", SqlDbType.VarChar);
                param10.Value = this.@CodedInstructions;
                cmd.Parameters.Add(param10);

                SqlParameter param11 = new SqlParameter("@Active", SqlDbType.Bit);
                param11.Value = this.@Active;
                cmd.Parameters.Add(param11);


                SqlParameter param17 = new SqlParameter("@AppWizComplete", SqlDbType.Int);
                param17.Value = this.@AppWizComplete;
                cmd.Parameters.Add(param17);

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
                SqlCommand cmd = new SqlCommand("spSetMenuDetail");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@SaveOption", SqlDbType.Int);
                param1.Value = sOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@MenuDetailId", SqlDbType.Int);
                param2.Value = this.MenuDetailId;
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
                    this.MenuDetailId = ar.Contains("MenuDetailId") ? (dr["MenuDetailId"].Equals(System.DBNull.Value) ? this.MenuDetailId : long.Parse(dr["MenuDetailId"].ToString())) : this.MenuDetailId;
                    this.MenuId = ar.Contains("MenuId") ? (dr["MenuId"].Equals(System.DBNull.Value) ? this.MenuId : long.Parse(dr["MenuId"].ToString())) : this.MenuId;
                    this.ParentMenuDetailId = ar.Contains("ParentMenuDetailId") ? (dr["ParentMenuDetailId"].Equals(System.DBNull.Value) ? this.ParentMenuDetailId : long.Parse(dr["ParentMenuDetailId"].ToString())) : this.ParentMenuDetailId;
                    this.SortOrder = ar.Contains("SortOrder") ? (dr["SortOrder"].Equals(System.DBNull.Value) ? this.SortOrder : long.Parse(dr["SortOrder"].ToString())) : this.SortOrder;
                    this.Text = ar.Contains("Text") ? (dr["Text"].ToString()) : this.Text;
                    this.Onclick = ar.Contains("Onclick") ? (dr["Onclick"].ToString()) : this.Onclick;
                    this.Image = ar.Contains("Image") ? (dr["Image"].ToString()) : this.Image;
                    this.Description = ar.Contains("Description") ? (dr["Description"].ToString()) : this.Description;
                    this.CodedInstructions = ar.Contains("CodedInstructions") ? (dr["CodedInstructions"].ToString()) : this.CodedInstructions;
                    this.Active = ar.Contains("Active") ? (dr["Active"].Equals(System.DBNull.Value) ? this.Active : dr["Active"].Equals(1)) : this.Active;
                    this.Menu = ar.Contains("Menu") ? (dr["Menu"].ToString()) : this.Menu;
                    this.Required = ar.Contains("Required") ? (dr["Required"].Equals(System.DBNull.Value) ? this.Required : dr["Required"].Equals(true)) : this.Required;
                    this.AppWizComplete = ar.Contains("AppWizComplete") ? long.Parse(dr["AppWizComplete"].ToString()) : this.AppWizComplete;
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
                SqlCommand cmd = new SqlCommand("spGetMenuDetail");
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter param1 = new SqlParameter("@QryOption", SqlDbType.Int);
                param1.Value = lOption;
                cmd.Parameters.Add(param1);

                SqlParameter param2 = new SqlParameter("@MenuDetailId", SqlDbType.Int);
                param2.Value = this.MenuDetailId;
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
