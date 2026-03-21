using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

namespace PrimaryPageControls2008
{
    /// <summary>
    /// Summary description for PrimaryCheckBoxList.
    /// </summary>
    [DefaultProperty("Text"),
        ToolboxData("<{0}:PrimaryCheckBoxList runat=server></{0}:PrimaryCheckBoxList>")]
    public class PrimaryCheckBoxList : System.Web.UI.WebControls.CheckBoxList
    {
        private string text;
        private ServerObject.YesNo _isPrimaryKey = ServerObject.YesNo.No;
        private ServerObject.YesNo _saveToDatabase = ServerObject.YesNo.Yes;
        private ServerObject.YesNo _isRequired = ServerObject.YesNo.No;
        private string _propertyName;
        private string _strSavePropertyName = "";
        private DataTable _selectedIds;
        private string _selectedIdsColumnName;

        [Bindable(true),
            Category("Appearance"),
            DefaultValue("")]
        #region Public Properties
        //		public override string Text 
        //		{
        //			get {return text;}
        //			set	{text = value;}
        //		}
        public ServerObject.YesNo IsPrimaryKey
        {
            get { return _isPrimaryKey; }
            set { _isPrimaryKey = value; }
        }
        public ServerObject.YesNo SaveToDatabase
        {
            get { return _saveToDatabase; }
            set { _saveToDatabase = value; }
        }
        public ServerObject.YesNo IsRequired
        {
            get { return _isRequired; }
            set { _isRequired = value; }
        }
        public string PropertyName
        {
            get { return _propertyName; }
            set { _propertyName = value; }
        }
        public string SavePropertyName
        {
            get { return _strSavePropertyName; }
            set { _strSavePropertyName = value; }
        }
        public DataTable SelectedIds
        {
            get { return _selectedIds; }
            set { _selectedIds = value; }
        }

        public string SelectedIdsColumnName
        {
            get { return _selectedIdsColumnName; }
            set { _selectedIdsColumnName = value; }
        }
        #endregion

        /// <summary> 
        /// Render this control to the output parameter specified.
        /// </summary>
        /// <param name="output"> The HTML writer to write out to </param>
        protected override void Render(HtmlTextWriter output)
        {
            base.Render(output);
        }

        #region Select Ids
        public void SelectIds(DataTable dt)
        {
            _selectedIds = dt;
            SelectIds();
        }
        public void SelectIds()
        {
            foreach (DataRow dr in SelectedIds.Rows)
            {
                string val = dr[_selectedIdsColumnName].ToString();
                this.Items.FindByValue(val).Selected = true;
            }
        }
        public void SelectAll(bool bln)
        {
            foreach (ListItem it in this.Items)
            {
                it.Selected = bln;
            }
        }
        #endregion
    }
}
