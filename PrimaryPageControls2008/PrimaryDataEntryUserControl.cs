using System;
using System.Collections.Generic;
using System.Text;

using System.Diagnostics;
using System.Web.UI.WebControls;
using System.Data;
using PrimarySecurity;
using System.Reflection;
using System.Web.UI;
//using PortfolioLib;
namespace PrimaryPageControls2008
{
    public abstract class PrimaryDataEntryUserControl : PrimaryUserControl
    {
        #region Private Variables
        //Load Option Used for loading DataEntry Control, 
        //Derived class will set this
        object _genericDefaultLoadOptionForDataEntry;
        //SaveOption Used for saving data from DataEntry Control to DataBase
        //Derived class will set this
        object _genericSaveOption;
        //Derived class will set this to specific Primary Item
        private PrimaryItem _genericPrimaryItem;
        #endregion

        #region Public Properties
        public object GenericSaveOption
        {
            get { return _genericSaveOption; }
            set { _genericSaveOption = value; }
        }
        public string PageKey
        {
            get { return this.Page.GetType().ToString(); }

        }
        public PrimaryItem GenericPrimaryItem
        {
            get { return _genericPrimaryItem; }
            set { _genericPrimaryItem = value; }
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
        public string ShowDe
        {
            get
            {
                if ((Session[PageKey + "showDe"] == null) || (Session[PageKey + "showDe"].ToString().Length == 0))
                    return "false";
                else
                    return (Session[PageKey + "showDe"].ToString());
            }
            set { Session[PageKey + "showDe"] = value; }
        }
        public string ShowDeOption
        {
            get
            {
                if ((this.Session[PageKey + "ShowDeOption"] == null) || (this.Session[PageKey + "ShowDeOption"].ToString().Length == 0))
                    return "NotSet";
                else
                    return (this.Session[PageKey + "ShowDeOption"].ToString());
            }
            set { this.Session[PageKey + "ShowDeOption"] = value; }

        }
        public object GenericDefaultLoadOptionForDataEntry
        {
            get
            {
                return _genericDefaultLoadOptionForDataEntry;
            }
            set { _genericDefaultLoadOptionForDataEntry = value; }
        }
        #endregion

        #region Abstract classes
        public abstract void InitializeGenericItemClass();
        #endregion

        #region Initialize Qry Strings
        public bool InitializeQryStrings()
        {
            try
            {
                ShowDe = PrimaryCrypt.Decrypt(Page.Request.QueryString["showde"]);
                ShowDeOption = PrimaryCrypt.Decrypt(Page.Request.QueryString["showdeOption"]);
                if (Page.Request.QueryString["loadId"] != null)
                    LoadId = long.Parse(PrimaryCrypt.Decrypt(Page.Request.QueryString["loadId"]));
                return true;
            }

            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                return false;
            }
        }
        #endregion

        #region Function to show/Hide Control
        public virtual bool ShowHideControl(string panelName)
        {
            if (ShowDe == "false")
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
        public virtual void DoGenericLoad(bool setPrimaryKey, bool initializeItem)
        {
            if (initializeItem == true)
                InitializeGenericItemClass();
            Type itemType = GenericPrimaryItem.GetType();
            string[] splitName;
            String typeString;
            String propertyLongName;
            string propertyName;
            string propertyNameWithOutItem;
            if (setPrimaryKey)
            {   typeString = itemType.ToString();
                splitName = typeString.Split('.');
                propertyLongName = splitName[1];
                propertyNameWithOutItem = propertyLongName.Substring(0, propertyLongName.Length - 4);
                propertyName = propertyNameWithOutItem + "Id";
                PropertyInfo property = GenericPrimaryItem.GetType().GetProperty(propertyName);
                property.SetValue(GenericPrimaryItem, LoadId, null);
            }
            GenericPrimaryItem.Load(GenericDefaultLoadOptionForDataEntry);
            PopulateUserControl(GenericPrimaryItem);
        }

        private void PopulateUserControl(PrimaryItem item)
        {
            try
            {
                PrimaryWebControl wCtl = new PrimaryWebControl();
                wCtl.PopulateWebControl(this, item);
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }
        }
        #endregion

        #region Generic Save Function
        public virtual bool DoGenericSave(bool initializeGenericItem)
        {
            try
            {
                if (initializeGenericItem)
                    InitializeGenericItemClass();

                PrimaryWebControl wCtl = new PrimaryWebControl();
                long id = 0;
                string pkFieldName = "";
                wCtl.GetPrimaryKeyValue(this, ref id, ref pkFieldName);
                wCtl.ControlsToSave(this, GenericPrimaryItem, id);
                //tngItem.Deleted = 1;
                GenericPrimaryItem.Save(GenericSaveOption);
                return true;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                return false;
            }
        }
        #endregion

        #region GenericSave, GenericClear, GenericCancel
        public virtual void DoGenericSaveAndAddNew()
        {
            ShowDe = "true";
            ShowGrd = "false";
            LoadId = -1;
            RaiseBubbleEvent("UPDATE", new System.EventArgs());
        }
        public virtual void DoGenericCancel()
        {
            ShowDe = "false";
            ShowGrd = "true";
            LoadId = -1;
            RaiseBubbleEvent("UPDATE", new System.EventArgs());
        }
        public virtual void DoGenericClear()
        {
            ShowDe = "true";
            ShowGrd = "false";
            LoadId = -1;
            RaiseBubbleEvent("UPDATE", new System.EventArgs());
        }
        #endregion

        #region Switch To GridView Mode
        public virtual void SwitchToGridViewMode()
        {
            ShowDe = "false";
            ShowGrd = "true";
            LoadId = -1;
            RaiseBubbleEvent("UPDATE", new System.EventArgs());
        }
        #endregion
    }
}