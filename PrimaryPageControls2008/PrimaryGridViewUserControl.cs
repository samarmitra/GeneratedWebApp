using System;
using System.Collections.Generic;
using System.Text;
using PrimarySecurity;
using System.Diagnostics;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.UI;
using System.Reflection;

namespace PrimaryPageControls2008
{
    public abstract class PrimaryGridViewUserControl : PrimaryUserControl
    {
        #region Private vars

        private PrimaryList _genericPrimaryList;
        private PrimaryItem _genericPrimaryItem;
        private object _genericDefaultLoadOption;
        private GridView _gridViewObject;



        #endregion

        #region Public Properties

        public string PageKey
        {
            get { return this.Page.GetType().ToString(); }

        }
        public GridView GridViewObject
        {
            get { return _gridViewObject; }
            set { _gridViewObject = value; }
        }
        public PrimaryList GenericPrimaryList
        {
            get { return _genericPrimaryList; }
            set { _genericPrimaryList = value; }
        }

        public PrimaryItem GenericPrimaryItem
        {
            get { return _genericPrimaryItem; }
            set { _genericPrimaryItem = value; }
        }

        public object GenericDefaultLoadOption
        {
            get
            {
                return _genericDefaultLoadOption;
            }
            set { _genericDefaultLoadOption = value; }
        }
        public bool HasSorting
        {
            get
            {
                if (this.Session[PageKey + "hasSorting"] == null)
                    return false;
                else
                    return bool.Parse(this.Session[PageKey + "hasSorting"].ToString());
            }
            set { this.Session[PageKey + "hasSorting"] = value; }

        }
        public long LoadId
        {
            get
            {
                if (this.Session[PageKey + "LoadId"] == null)
                    return 0;
                else
                    return long.Parse(this.Session[PageKey + "LoadId"].ToString());
            }
            set { this.Session[PageKey + "LoadId"] = value; }
        }

        public string ShowGrd
        {
            get
            {
                if ((this.Session[PageKey + "showGrd"] == null) || (this.Session[PageKey + "showGrd"].ToString().Length == 0))
                    return "false";
                else
                    return (this.Session[PageKey + "showGrd"].ToString());
            }
            set { this.Session[PageKey + "showGrd"] = value; }

        }

        public string ShowGrdOption
        {
            get
            {
                if ((this.Session[PageKey + "showGrdOption"] == null) || (this.Session[PageKey + "showGrdOption"].ToString().Length == 0))
                    return "NotSet";
                else
                    return (this.Session[PageKey + "showGrdOption"].ToString());
            }
            set { this.Session[PageKey + "showGrdOption"] = value; }

        }

        public string ShowDe
        {
            get
            {
                if ((this.Session[PageKey + "showDe"] == null) || (this.Session[PageKey + "showDe"].ToString().Length == 0))
                    return "false";
                else
                    return (this.Session[PageKey + "showDe"].ToString());
            }
            set { this.Session[PageKey + "showDe"] = value; }
        }



        #endregion

        #region abstract and virtual functions

        //these require overload
        public abstract void LoadGridView();
        public abstract void InitializeGenericListAndItemClasses();

        //If not implemented in derived class this function will run and do nothing
        public virtual void SetFilterParamValue(PrimaryList listObj)
        { }

        #endregion

        #region Initialize QryStrings into Session

        public void GenericInitializeSessionVars(bool hasSorting)
        {
            try
            {
                //All these are saved in session
                HasSorting = hasSorting;
                ShowGrd = PrimaryCrypt.Decrypt(Page.Request.QueryString["showGrd"]);
                ShowGrdOption = PrimaryCrypt.Decrypt(Page.Request.QueryString["showGrdOption"]);
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }
        }
        #endregion

        #region Hide/Show control
        public virtual bool HideShowControl(string panelName)
        {
            if (ShowGrd == "false")
            {
                Control wc = (Control)FindControl(panelName);
                if (wc != null)
                    wc.Visible = false;
                return false;
            }
            else
            {
                Control wc = (Control)FindControl(panelName);
                if (wc != null)
                    wc.Visible = true;
                return true;
            }
        }
        #endregion

        #region Generic Load Functions
        public virtual void DoGenericLoad(bool InitializeListClass)
        {
            try
            {
                if (InitializeListClass)
                    InitializeGenericListAndItemClasses();

                //if filter isin't enabled in specific class base class function does nothing
                SetFilterParamValue(_genericPrimaryList);
                DataSet ds = GenericPrimaryList.GetDataSet(GenericDefaultLoadOption);

                if (this.HasSorting)
                    GridViewObject.DataSource = SortDataTable(ds);
                else
                    GridViewObject.DataSource = ds;

                GridViewObject.DataBind();
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ex;
            }

        }

        public virtual void DoGenericLoad(PrimaryList pList, object loadOption)
        {
            try
            {
                //if filter isin't enabled in specific class SetFilterParamValue does nothing
                SetFilterParamValue(_genericPrimaryList);
                DataSet ds = pList.GetDataSet(loadOption);

                if (this.HasSorting)
                    GridViewObject.DataSource = SortDataTable(ds);
                else
                    GridViewObject.DataSource = ds;

                GridViewObject.DataBind();
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ex;
            }
        }
        #endregion

        #region Generic Sorting And Helper Functions

        public virtual void DoGenericSort(Object sender, GridViewSortEventArgs e)
        {
            try
            {
                GridView gv = (GridView)sender;
                gv.PageIndex = 0;
                DetermineSortDirection(e);
                GridViewSortExpression = e.SortExpression;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ex;
            }
        }

        private void DetermineSortDirection(GridViewSortEventArgs e)
        {
            try
            {
                bool firstTimeCallingSort = (GridViewSortExpression == string.Empty);
                bool changedSortExpression = (GridViewSortExpression != e.SortExpression);

                if ((!firstTimeCallingSort) && (!changedSortExpression))
                    SwitchSortDirections();
                else
                    GridViewSortDirection = "ASC";
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ex;
            }

        }

        protected DataView SortDataTable(DataSet dataSet)
        {
            try
            {
                if (dataSet != null)
                {
                    DataView dataView = new DataView(dataSet.Tables[0]);
                    if (GridViewSortExpression != string.Empty)
                    {
                        dataView.Sort = string.Format("{0} {1}", GridViewSortExpression, GridViewSortDirection);

                    }
                    return dataView;
                }
                else
                {
                    return new DataView();
                }
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ex;
            }
        }

        private string GridViewSortDirection
        {
            get { return ViewState["SortDirection"] as string ?? "ASC"; }
            set { ViewState["SortDirection"] = value; }
        }

        private string GridViewSortExpression
        {
            get { return ViewState["SortExpression"] as string ?? string.Empty; }
            set { ViewState["SortExpression"] = value; }
        }

        private string SwitchSortDirections()
        {
            switch (GridViewSortDirection)
            {
                case "ASC":
                    GridViewSortDirection = "DESC";
                    break;
                case "DESC":
                    GridViewSortDirection = "ASC";
                    break;
            }
            return GridViewSortDirection;
        }

        public void DoGenericAddGlyph(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    GridView gv = (GridView)sender;
                    Label glyph = new Label();
                    glyph.EnableTheming = false;
                    glyph.Font.Name = "webdings";
                    glyph.Font.Size = FontUnit.Small;
                    glyph.Text = (GridViewSortDirection == "ASC" ? "6" : "5");

                    //find the column to be sorted by
                    for (int i = 0; i < gv.Columns.Count; i++)
                    {
                        string ColExpr = gv.Columns[i].SortExpression;
                        if (ColExpr != "" && ColExpr == GridViewSortExpression)
                            e.Row.Cells[i].Controls.Add(glyph);
                    }
                }
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ex;
            }
        }
        #endregion

        #region Generic Paging
        public virtual void DoPageGenericClass(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView gv = (GridView)sender;
                gv.PageIndex = e.NewPageIndex;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ex;
            }
        }

        #endregion

        #region Generic Editing, Generic Add New,  And HelperFunctions

        public virtual void DoGenericEditRow(object sender, GridViewEditEventArgs e)
        {
            GridView gv = (GridView)sender;
            string strId = gv.Rows[e.NewEditIndex].Cells[0].Text;
            SwitchOverToEditMode(long.Parse(strId));
        }

        public virtual void SwitchOverToEditMode(long primaryKeyValue)
        {
            GridViewObject.PageIndex = 0;
            ShowGrd = "false";
            ShowDe = "true";
            LoadId = primaryKeyValue;
            RaiseBubbleEvent("UPDATE", new System.EventArgs());
        }
        public virtual void DoAddNewGeneric()
        {
            SwitchOverToEditMode(-1);
        }
        #endregion

        #region Generic Deleting

        public virtual void DoGenericDeleteRow(object sender, GridViewCommandEventArgs e, object loadOption, object saveOption)
        {
            try
            {
                GridView gv = (GridView)sender;
                string strId = e.CommandArgument.ToString();
                long primaryId = long.Parse(strId);
                InitializeGenericListAndItemClasses();

                Type itemType = GenericPrimaryItem.GetType();
                string[] splitName;
                String typeString;
                String propertyLongName;
                string propertyName;
                string propertyNameWithOutItem;

                typeString = itemType.ToString();
                splitName = typeString.Split('.');
                propertyLongName = splitName[1];
                propertyNameWithOutItem = propertyLongName.Substring(0, propertyLongName.Length - 4);
                propertyName = propertyNameWithOutItem + "Id";


                PropertyInfo property = GenericPrimaryItem.GetType().GetProperty(propertyName);
                property.SetValue(GenericPrimaryItem, primaryId, null);
                GenericPrimaryItem.Load(loadOption);


                property = GenericPrimaryItem.GetType().GetProperty("Deleted");
                property.SetValue(GenericPrimaryItem, "1", null);
                GenericPrimaryItem.Save(saveOption);

                //reset page Index to 0
                gv.PageIndex = 0;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }
        }
        #endregion
    }

}