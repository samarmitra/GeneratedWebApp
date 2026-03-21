using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.Drawing;
using System.Collections.Specialized;
//using PrimaryPageControls2008;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;


namespace PrimaryPageControls2008
{
	#region delegates
	public delegate void DrawRecord(object o, long rowCounter);
	public delegate void InitializeParentControl();
	public delegate void SaveToDatabase();
	public delegate void DrawHeader();
	public delegate void ExtendDrawRecord(object o, long rowCounter, PrimaryItem item);
	public delegate void ExtendDrawRecord2(object o, long rowCounter, PrimaryItem item);
	public delegate void ExtendSaveRecord(object o, long rowCounter, PrimaryItem item);
	public delegate void ExtendFirstRowLoad(object o, long rowCounter, PrimaryItem item);
	public delegate void ExtendLastRowLoad(object o, long rowCounter, PrimaryItem item);


	public delegate long GetForeignKeyValue(long rowCount);
	#endregion

	[PersistChildren(true),
	PersistenceMode(PersistenceMode.InnerProperty),
	ParseChildren(ChildrenAsProperties = true)] 
	public class PrimaryWebControl:WebControl, INamingContainer
	{
		#region global vars
		/// <GoabalVars>
		/// 
		/// </GlobalVars>
		//enum used to hold and check user action
		public enum Action
		{
			LoadFromSQL, LoadFromIIS, AddRow, Save
		}

		long _rowCounter = 0;
		Table _table;
		Action _action;
		public DrawRecord DelegatedDrawSingleRecord;
		public InitializeParentControl InitializeParentControlFunction;
		public SaveToDatabase SaveToDatabaseFunction;
		public DrawHeader DrawHeaderFunction;
		public ExtendDrawRecord DelegatedExtendDrawRecord;
		public ExtendDrawRecord2 DelegatedExtendDrawRecord2;
		public ExtendSaveRecord DelegatedExtendSaveRecord;
		public GetForeignKeyValue DelegatedGetForeignKeyValue;
		public ExtendFirstRowLoad DelegatedExtendFirstRowLoad;
		public ExtendLastRowLoad DelegatedExtendLastRowLoad;
		PrimaryList _records;
		object _record;
		string _actionStringName ="";
		bool _pageSaved;
		bool _addBlankRow;
		string _fromPage;
		PrimaryList _savedIds;
		protected string _strWebUserControlName;

		protected object _saveOption;
		protected PrimaryItem _primarySaveItem;
		protected string _controlPrefix;
		protected string _controlHolder;
		protected long _lngControlIndex;
		protected string _strForeignKeyName;
		#endregion

		#region constructors
		public PrimaryWebControl()
		{
			PageAction = Action.LoadFromSQL;
			AddBlankRow = false;
			this.ControlPrefix = "UserCtl";
			this.ControlHolder = "tblmain";
			this.SaveOption = 1;
		}
		#endregion

		#region Properties
		public string ForeignKeyName
		{
			get {return _strForeignKeyName;}
			set {_strForeignKeyName = value;}
		}
		public string ControlPrefix
		{
			get {return _controlPrefix;}
			set {_controlPrefix = value;}
		}
		public string ControlHolder
		{
			get {return _controlHolder;}
			set {_controlHolder = value;}
		}
		public object SaveOption
		{
			get {return _saveOption;}
			set {_saveOption = value;}
		}
		public PrimaryItem PrimarySaveItem
		{
			get {return _primarySaveItem;}
			set {_primarySaveItem = value;}
		}
		public PrimaryList SavedIds
		{
			get {return _savedIds;}
			set {_savedIds = value;}
		}
		public string FromPage
		{
			get {return _fromPage;}
			set {_fromPage = value;}
		}
		public bool AddBlankRow
		{
			get {return _addBlankRow;}
			set {_addBlankRow = value;}
		}
		//use custom attribute to establish course of rendering
		//for page
		public Action PageAction
		{
			get {return _action;}
			set {_action = value;}
		}

		//the properties for the class
		public PrimaryList Records
		{
			get {return _records;}
			set {_records = value;}
		}

		public object Record
		{
			get {return _record;}
			set {_record = value;}
		}

		public Table ControlTable
		{
			get {return _table;}
			set {_table = value;}
		}

		public long RowCounter
		{
			get {return _rowCounter;}
			set {_rowCounter = value;}
		}

		public string ActionStringName
		{
			get {return _actionStringName;}
			set 
			{
				//decide if to use default value or value set by code
				if ((value == "default") && _actionStringName == "")
				{
					_actionStringName = this.ClientID.Replace("_", ":") + ":txtAction";
				}
				else if (value != "default")
				{
					_actionStringName = value;
				}
			}
		}
		
		//is used to denote whether page has been save
		public bool PageSaved
		{
			get {return _pageSaved;}
			set {_pageSaved = value;}
		}

		public string WebUserControlName
		{
			get {return _strWebUserControlName;}
			set {_strWebUserControlName = value;}
		}
		public long ControlIndex
		{
			get {return _lngControlIndex;}
			set {_lngControlIndex = value;}
		}
		#endregion

		#region page load and init functions
		protected override void OnInit(EventArgs e)
		{
			this.ActionStringName = "default";
			SavedIds = new PrimaryList();
			PageSaved = false;
			if (Page.IsPostBack)
			{
				if (Page.Request.Params["txtGlobalAction"].ToString() == "")
				{
					PageAction = (Action)Convert.ToInt16(Page.Request.Params[ActionStringName]);
				}
				else
				{
					PageAction = (Action)Convert.ToInt16(Page.Request.Params["txtGlobalAction"]);
				}

			}
		 }
		#endregion

		#region child control functions
		protected override void CreateChildControls()
		{
			try
			{
				HtmlInputHidden hd;	
				if (PageAction == Action.LoadFromSQL)
				{
					//reset rowcounter when data loaded from SQL
					RowCounter = 0;
					//create the web control
					//iterate through the list from the database
					foreach (object record in Records)
					{
						RowCounter++;
						DelegatedDrawSingleRecord(record, RowCounter);
					}
					//this is needed for pages where i don't want the new row
					//to appear at the bottom of the list. instead it should
					//be all by iteself
					if ((!Page.IsPostBack) && AddBlankRow && (RowCounter == 0))
					{
						RowCounter++;
						DelegatedDrawSingleRecord(Record, RowCounter);
					}
					if ((RowCounter == 0) && (AddBlankRow))
					{
						RowCounter++;
						DelegatedDrawSingleRecord(Record, RowCounter);
					}
				}
				else if (PageAction == Action.AddRow)
				{
					RowCounter = Convert.ToInt16(ViewState["Rows"]) + 1;
					int i;
					for (i=1; i <= (RowCounter); ++i)
					{
						DelegatedDrawSingleRecord(Record, i);
					}
					RowCounter = i - 1;
				}
				else if ((PageAction == Action.Save) || (PageAction == Action.LoadFromIIS))
				{
					RowCounter = Convert.ToInt16(ViewState["Rows"]);
					int i;
					for (i=1; i <= (RowCounter); ++i)
					{
						DelegatedDrawSingleRecord(Record, i);
					}
					RowCounter = i - 1;
				}
				ViewState["Rows"] = RowCounter;
				hd = new HtmlInputHidden();
				hd.ID = "txtAction";
				hd.Value = "1";
				Controls.Add(hd);
				hd = new HtmlInputHidden();
				hd.ID = "txtRows";
				hd.Value = RowCounter.ToString();
				Controls.Add(hd);
			}
			catch (CaughtException ce)
			{
				string qryString;
				qryString = "msg=" + ce.ErrorMessage.Replace("\n", "-").Replace("\r", "-") + " - " + ce.Message + "&";
				qryString += "method=" + ce.MethodName + "&";
				qryString += "app=" + ce.AppName + "&";
				qryString += "source=" + ce.Source + "&";
				Page.Response.Redirect("error.aspx?" + qryString, true);
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("CreateChildControl", "LectureSeries", "PrimaryWebControl");
				string qryString;
				qryString = "msg=" + ce.ErrorMessage.Replace("\n", "-").Replace("\r", "-") + " - " + ce.Message + "&";
				qryString += "method=" + ce.MethodName + "&";
				qryString += "app=" + ce.AppName + "&";
				qryString += "source=" + ce.Source + "&";
				Page.Response.Redirect("error.aspx?" + qryString, true);
			}
		}
		#endregion

		#region onPreRender and Render
		protected override void OnPreRender (EventArgs e)
		{
			try
			{
				if((PageAction == Action.LoadFromSQL) && Page.IsPostBack)
				{
					InitializeParentControlFunction();
					CreateChildControls();
				}
				else if ((PageAction == Action.Save) && (Page.IsValid) && (!PageSaved))
				{
					SaveToDatabaseFunction();
					PageSaved = true;
				}
				//((HtmlInputHidden)Page.FindControl(ActionStringName)).Value = "0";
				((HtmlInputHidden)this.FindControl("txtAction")).Value = "1";
				
				//((HtmlInputHidden)Page.FindControl(this.ID + ":txtRows")).Value = this.RowCounter.ToString();
				((HtmlInputHidden)this.FindControl("txtRows")).Value = this.RowCounter.ToString();
				
			}
			catch (CaughtException ce)
			{
				string qryString;
				qryString = "msg=" + ce.ErrorMessage.Replace("\n", "-").Replace("\r", "-") + " - " + ce.Message + "&";
				qryString += "method=" + ce.MethodName + "&";
				qryString += "app=" + ce.AppName + "&";
				qryString += "source=" + ce.Source + "&";
				Page.Response.Redirect("error.aspx?" + qryString, true);
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("OnPreRender", "LectureSeries", "PrimaryWebControl");
				string qryString;
				qryString = "msg=" + ce.ErrorMessage.Replace("\n", "-").Replace("\r", "-") + " - " + ce.Message + "&";
				qryString += "method=" + ce.MethodName + "&";
				qryString += "app=" + ce.AppName + "&";
				qryString += "source=" + ce.Source + "&";
				Page.Response.Redirect("error.aspx?" + qryString, true);
			}
		}
		protected override void Render(HtmlTextWriter output)
		{
			try
			{
				base.Render(output);
			}
			catch (CaughtException ce)
			{
				string qryString;
				qryString = "msg=" + ce.ErrorMessage.Replace("\n", "-").Replace("\r", "-") + " - " + ce.Message + "&";
				qryString += "method=" + ce.MethodName + "&";
				qryString += "app=" + ce.AppName + "&";
				qryString += "source=" + ce.Source + "&";
				Page.Response.Redirect("error.aspx?" + qryString, false);
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("Render", "LectureSeries", "PrimaryWebControl");
				string qryString;
				qryString = "msg=" + ce.ErrorMessage.Replace("\n", "-").Replace("\r", "-") + " - " + ce.Message + "&";
				qryString += "method=" + ce.MethodName + "&";
				qryString += "app=" + ce.AppName + "&";
				qryString += "source=" + ce.Source + "&";
				Page.Response.Redirect("error.aspx?" + qryString, false);
			}
		}

		#endregion

		#region main cotrol table inistialization code
		///<InitializeParentControl>
		///this function is used to intilialize the Parent control
		///that wil be rendered on the html page.
		///This function can be overridden aby a derived class
		///if the html structure varies
		///</InitializeParentControl>
		protected virtual void InitializeParentControl()
		{
			Controls.Clear();
			ControlTable = new Table();
			ControlTable.Width = Unit.Percentage(100);
			ControlTable.CellPadding = 0;
			ControlTable.CellSpacing = 0;
			Controls.Add(ControlTable);	
		}
		#endregion

		#region load/draw routine
		protected virtual void DrawSingleRecord(object o, long rowCount)
		{
			try
			{
				TableRow row;
				TableCell cell;
				PrimaryItem item = (PrimaryItem)o;
				System.Web.UI.Control web = (System.Web.UI.Control)Page.LoadControl(WebUserControlName);
				web.ID = "UserCtl" + rowCount.ToString();
				row = new TableRow();
				cell = new TableCell();
				cell.HorizontalAlign = HorizontalAlign.Left;
				cell.Controls.Add(web);
				row.Controls.Add(cell);
				ControlTable.Rows.Add(row);
				//show header with first row
				if (rowCount == 1)//first row
				{
					web.FindControl("header").Visible = true;
					//check to see if anything special needs to be done
					//when the first row is loaded
					if (DelegatedExtendFirstRowLoad != null)
						DelegatedExtendFirstRowLoad(web, rowCount, item);
				}
				else
				{
					web.FindControl("header").Visible = false;
				}
				//do anything that needs to be done before that auto load
				//executes
				if (DelegatedExtendDrawRecord != null)
					DelegatedExtendDrawRecord(web, rowCount, item);
				this.EnsureChildControls();
				this.PopulateWebControl(web, item);
				//do anything that needs to be done after PopulateWebControl
				//is complete

				//PopulateWebControl description
				//PopulateWebControl, found in PrimaryWebControl, iterates through the webusercontrol,
				//checks to see if the control is a member of the PrimaryPageControl, gets
				//the Property name from which to get the data and then populates the field.
				if (DelegatedExtendDrawRecord2 != null)
					DelegatedExtendDrawRecord2(web, rowCount, item);
				//handle last row. check to see if anything
				//special needs to be done.
				if (PageAction == Action.LoadFromSQL)
				{
					if ((rowCount == this.Records.ListCount) ||
						(this.Records.ListCount == 0))
					{
						if (DelegatedExtendLastRowLoad != null)
							DelegatedExtendLastRowLoad(web, rowCount, item);
					}
				}
				else if ((PageAction == Action.AddRow) ||
					(PageAction == Action.Save) || (PageAction == Action.LoadFromIIS))
				{
					if (rowCount == this.RowCounter)
					{
						if (DelegatedExtendLastRowLoad != null)
							DelegatedExtendLastRowLoad(web, rowCount, item);
					}
				}
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("DrawSingleRecord", "LectureSeries", "PrimaryWebControl");
				throw ce;
			}		
		}

		public void PopulateWebControl(Control web, PrimaryItem pItem)
		{
			try
			{
				foreach (Control ctl in web.Controls)
				{
                    try
                    {
                        switch (ctl.ToString())
                        {
                            case "PrimaryPageControls2008.PrimaryTextBox":
                                {
                                    PrimaryTextBox prim = (PrimaryTextBox)ctl;
                                    prim.Text = Convert.ToString(pItem.GetPropertyValue(prim.PropertyName));
                                    break;
                                }
                            case "PrimaryPageControls2008.PrimaryCheckBox":
                                {
                                    PrimaryCheckBox prim = (PrimaryCheckBox)ctl;
                                    if (Convert.ToString(pItem.GetPropertyValue(prim.PropertyName)) ==
                                        ServerObject.FLAG_TRUE)
                                    {
                                        prim.Checked = true;
                                    }
                                    else if (pItem.GetPropertyValue(prim.PropertyName).ToString().ToUpper() ==
                                        true.ToString().ToUpper())
                                    {
                                        prim.Checked = true;
                                    }
                                    else
                                    {
                                        prim.Checked = false;
                                    }

                                    break;
                                }
                            case "PrimaryPageControls2008.PrimaryLiteralControl":
                                {
                                    PrimaryLiteralControl lit = (PrimaryLiteralControl)ctl;
                                    lit.PrimaryDefaultText = Convert.ToString(pItem.GetPropertyValue(lit.PropertyName));
                                    break;
                                }
                            case "PrimaryPageControls2008.PrimaryDropDown":
                                {
                                    PrimaryDropDown ddl = (PrimaryDropDown)ctl;
                                    string val = Convert.ToString(pItem.GetPropertyValue(ddl.PropertyName));
                                    if (val != "")
                                    {
                                        if (val != "0")
                                        {
                                            try
                                            {
                                                ddl.SelectedValue = val;
                                            }
                                            catch { }
                                        }
                                    }
                                    break;
                                }
                            case "PrimaryPageControls2008.PrimaryRadioButtonList":
                                {
                                    PrimaryRadioButtonList rdo = (PrimaryRadioButtonList)ctl;
                                    string val = Convert.ToString(pItem.GetPropertyValue(rdo.PropertyName));
                                    if (val != "")
                                    {
                                        if (val != "0")
                                        {
                                            rdo.SelectedValue = val;
                                        }

                                    }
                                    break;
                                }
                            default:
                                if (ctl.Controls.Count > 0)
                                {
                                    string fieldName = ctl.ID;
                                    if (ctl.ID == null)
                                    {
                                        fieldName = "";
                                    }
                                    if (fieldName.IndexOf("DoNotEnter") == -1)
                                    {
                                        PopulateWebControl(ctl, pItem);
                                    }
                                    
                                }
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                        //throw ce;
                    }
				}
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("PopulateWebControl", "LectureSeries", "PrimaryWebControl");
				throw ce;
			}
		}
		#endregion

		#region save rourines
		public void SaveRows()
		{
			long rowCount;
			string controlName;
			rowCount = Convert.ToInt16(ViewState["Rows"]);
			for (int i = 1; i <= rowCount; i++)
			{
				controlName = ControlPrefix + i.ToString() + ":" + ControlHolder ;
				Control ctl = this.FindControl(controlName);
				long id = 0;
				string pkFieldName = "";
				GetPrimaryKeyValue(ctl, ref id, ref pkFieldName);
				bool isValid = true;
				if (this.ValidRequiredFields(ctl, id, ref isValid))
				{
					ControlsToSave(ctl, PrimarySaveItem, id);
					if (DelegatedGetForeignKeyValue != null)
					{
						//((EvalResponseItem) PrimarySaveItem).EvalId = DelegatedGetForeignKeyValue(this.ControlIndex);
						PrimarySaveItem.AssignPropertyValue(this.ForeignKeyName, Convert.ToString(DelegatedGetForeignKeyValue(this.ControlIndex)));
					}
					PrimarySaveItem.Save(SaveOption, ref id);
					((PrimaryTextBox)this.FindControl(this.ControlPrefix + i.ToString()).FindControl(pkFieldName)).Text = id.ToString();
					SavedIds.Add(id, i - 1);
				}
			}
		}
		public bool GetPrimaryKeyValue(Control control, ref long id, ref string pkFieldName)
		{
			foreach (Control ctl in control.Controls)
			{
				switch (ctl.ToString())
				{
					case "PrimaryPageControls2008.PrimaryTextBox":
					{
						PrimaryTextBox pt = (PrimaryTextBox)ctl;
						if (pt.IsPrimaryKey == PrimaryPageControls2008.ServerObject.YesNo.Yes)
						{
							id =  ServerObject.ConvertForNewId(Convert.ToString(pt.Text));
							pkFieldName = pt.ID;
							return true;
						}
						break;
					}
					default:
						//only iterate thru child object if the name does
						//not contain tblMain. tblMain name is used for controls
						//that inherit the PrimaryWebControl. those controls have
						//their own save routine
						if (ctl.Controls.Count > 0)
						{
							string fieldName = ctl.ID;
							if (ctl.ID == null)
							{
								fieldName = "";
							}
							if (fieldName.IndexOf("tblMain") == -1)
							{
								if (GetPrimaryKeyValue(ctl, ref id, ref pkFieldName))
								{
									return true;
								}
							}
						}
						break;
				}
			}
			return false;
		}

		protected bool ValidRequiredFields(System.Web.UI.Control control, long lngPrimaryKeyValue, ref bool isValid)
		{
			//only if new check to see that valid fields are filled
			if (lngPrimaryKeyValue <= 0)
			{
				foreach (Control ctl in control.Controls)
				{
					switch (ctl.ToString())
					{
						case "PrimaryPageControls2008.PrimaryTextBox":
						{
							PrimaryTextBox pt = (PrimaryTextBox)ctl;
							if ((pt.IsRequired == PrimaryPageControls2008.ServerObject.YesNo.Yes)
								&& (pt.Text.Trim() == ""))
							{
								isValid = false;
							}
							break;
						}
						case "PrimaryPageControls2008.PrimaryDropDown":
						{
							PrimaryDropDown pdd = (PrimaryDropDown)ctl;
							if ((pdd.IsRequired == PrimaryPageControls2008.ServerObject.YesNo.Yes)
								&& (pdd.SelectedValue == "-1"))
							{
								isValid = false;
							}
							break;
						}

						default:
							//only iterate thru child object if the name does
							//not contain tblMain. tblMain name is used for controls
							//that inherit the PrimaryWebControl. those controls have
							//their own save routine. so to prevent this
							//code from iterating through a child comtrol,
							//i added the field name check
							if (ctl.Controls.Count > 0)
							{
								string fieldName = ctl.ID;
								if (ctl.ID == null)
								{
									fieldName = "";
								}
								if (fieldName.IndexOf("tblMain") == -1)
								{
									ValidRequiredFields(ctl, lngPrimaryKeyValue, ref isValid);
								}
							}
							break;
					}
				}
			}
			return isValid;
		}

		public void ControlsToSave(System.Web.UI.Control control, PrimaryItem pItem, long id)
		{
			try
			{
				foreach (Control ctl in control.Controls)
				{
					switch (ctl.ToString())
					{
						case "PrimaryPageControls2008.PrimaryTextBox":
						{
							PrimaryTextBox prim = (PrimaryTextBox)ctl;
							if (prim.SaveToDatabase == PrimaryPageControls2008.ServerObject.YesNo.Yes)
							{
								if (prim.IsPrimaryKey == PrimaryPageControls2008.ServerObject.YesNo.Yes)
								{
									if (prim.SavePropertyName.Trim() != "")
									{
										pItem.AssignPropertyValue(prim.SavePropertyName, id.ToString());
									}
									else
									{
										pItem.AssignPropertyValue(prim.PropertyName, id.ToString());
									}
								}
								else
								{
									if (prim.SavePropertyName.Trim() != "")
									{
										pItem.AssignPropertyValue(prim.SavePropertyName, prim.Text.Trim());
									}
									else
									{
										pItem.AssignPropertyValue(prim.PropertyName, prim.Text.Trim());
									}
								}
							}
							break;
						}
						case "PrimaryPageControls2008.PrimaryDropDown":
						{
							PrimaryDropDown prim = (PrimaryDropDown)ctl;
							if (prim.SaveToDatabase == PrimaryPageControls2008.ServerObject.YesNo.Yes)
							{
								pItem.AssignPropertyValue(prim.PropertyName, prim.SelectedValue);
							}
							break;
						}
						case "PrimaryPageControls2008.PrimaryRadioButtonList":
						{
							PrimaryRadioButtonList prim = (PrimaryRadioButtonList)ctl;
							if (prim.SaveToDatabase == PrimaryPageControls2008.ServerObject.YesNo.Yes)
							{
								if (prim.SelectedValue != "")
								{
									if (prim.SavePropertyName.Trim() != "")
									{
										pItem.AssignPropertyValue(prim.SavePropertyName, prim.SelectedValue);
									}
									else
									{
										pItem.AssignPropertyValue(prim.PropertyName, prim.SelectedValue);
									}
								}
								else 
								{
									pItem.AssignPropertyValue(prim.SavePropertyName, "0");
								}
							}
							break;
						}

						case "PrimaryPageControls2008.PrimaryCheckBox":
						{
							PrimaryCheckBox prim = (PrimaryCheckBox)ctl;
							if (prim.SaveToDatabase == PrimaryPageControls2008.ServerObject.YesNo.Yes)
							{
								if (prim.Checked)
								{
									pItem.AssignPropertyValue(prim.PropertyName, ServerObject.FLAG_TRUE);
								}
								else
								{
									pItem.AssignPropertyValue(prim.PropertyName, ServerObject.FLAG_FALSE);
								}
							}
							break;
						}
						default:
							//only iterate thru child object if the name does
							//not contain tblMain. tblMain name is used for controls
							//that inherit the PrimaryWebControl. those controls have
							//their own save routine
							if (ctl.Controls.Count > 0)
							{
								string fieldName = ctl.ID;
								if (ctl.ID == null)
								{
									fieldName = "";
								}
								if (fieldName.IndexOf("DoNotEnter") == -1)
								{
									ControlsToSave(ctl, pItem, id);
								}
							}
							break;
					}
				}
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("ControlsToSave", "LectureSeries", "PrimaryWebControl");
				throw ce;
			}	
		}
		private void Save()
		{
			try
			{

			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("PrimaryWebControl.cs", "PrimaryPageControls2008", "Save");
				throw ce;
			}
		}

		#endregion

		#region load dataset
		public DataSet GetDataSet(PrimaryItem item, object lOption)
		{
			try
			{
				DataSet ds = item.GetDataSet(lOption);
				return ds;
			}
			catch (CaughtException ce)
			{
				throw ce;
			}
			catch (Exception ex)
			{
				CaughtException ce = new CaughtException(ex);
				ce.SetAttributes("GetDataSet", "PrimaryWebControl", "PrimaryWebControl");
				throw ce;
			}
		}
		#endregion

        #region Random Functions
        public Control FindControlRecursive(Control root, string id)
        {
            if (root.ID == id)
            {
                return root;
            }
            foreach (Control c in root.Controls)
            {
                Control t = FindControlRecursive(c, id);
                if (t != null)
                {
                    return t;
                }
            }
            return null;
        }
        #endregion

        #region Filter Functions
        public string GetFilterExpression(Control tbl, ref string filter)
        {
            foreach (Control ctl in tbl.Controls)
            {
                switch (ctl.ToString())
                {
                    case "PrimaryPageControls2008.PrimarySearchBox":
                        {
                            PrimarySearchBox prim = (PrimarySearchBox)ctl;
                            if (prim.Text != "" && FilterSecurity(prim.Text))
                            {
                                if (filter != "")
                                    filter += " and ";
                                filter += prim.PropertyName;
                                filter += " like '%" + prim.Text + "%'";
                            }
                            break;
                        }
                    default:
                        if (ctl.Controls.Count > 0)
                        {
                            GetFilterExpression(ctl, ref filter);
                        }
                        break;
                }
            }
            return filter;
        }

        private bool FilterSecurity(string text)
        {
            if (text.ToUpper().Contains(" OR ") || text.ToUpper().Contains(" AND "))
                return false;
            return true;
        }

        #endregion



        public void MakeReadOnly(Control web)
        {
            try
            {
                foreach (Control ctl in web.Controls)
                {
                    try
                    {
                        switch (ctl.ToString())
                        {
                            case "PrimaryPageControls2008.PrimaryTextBox":
                                {
                                    PrimaryTextBox prim = (PrimaryTextBox)ctl;
                                    prim.Enabled = false;
                                     break;
                                }
                            case "PrimaryPageControls2008.PrimaryCheckBox":
                                {
                                    PrimaryCheckBox prim = (PrimaryCheckBox)ctl;
                                    prim.Enabled = false;

                                    break;
                                }
                            //case "PrimaryPageControls2008.PrimaryLiteralControl":
                            //    {
                            //        PrimaryLiteralControl lit = (PrimaryLiteralControl)ctl;
                            //        lit.PrimaryDefaultText = Convert.ToString(pItem.GetPropertyValue(lit.PropertyName));
                            //        break;
                            //    }
                            case "PrimaryPageControls2008.PrimaryDropDown":
                                {
                                    PrimaryDropDown ddl = (PrimaryDropDown)ctl;
                                    ddl.Enabled = false;
                                    break;
                                }
                            case "PrimaryPageControls2008.PrimaryRadioButtonList":
                                {
                                    PrimaryRadioButtonList rdo = (PrimaryRadioButtonList)ctl;
                                    rdo.Enabled = false;
                                    break;
                                }

                            case "PrimaryPageControls2008.PrimaryButton":
                                {
                                    PrimaryButton btn = (PrimaryButton)ctl;
                                    btn.Visible = false;
                                    break;
                                }
                            //case "System.Web.UI.WebControls.Button":
                            //    {
                            //        Button btn = (Button)ctl;
                            //        btn.Visible = false;
                            //        break;
                            //    }
                            default:
                                if (ctl.Controls.Count > 0)
                                {
                                    string fieldName = ctl.ID;
                                    if (ctl.ID == null)
                                    {
                                        fieldName = "";
                                    }
                                    if (fieldName.IndexOf("DoNotEnter") == -1)
                                    {
                                        MakeReadOnly(ctl);
                                    }

                                }
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                        //throw ce;
                    }
                }
            }
            catch (CaughtException ce)
            {
                throw ce;
            }
            catch (Exception ex)
            {
                CaughtException ce = new CaughtException(ex);
                ce.SetAttributes("PopulateWebControl", "LectureSeries", "PrimaryWebControl");
                throw ce;
            }
        }




    }
}
