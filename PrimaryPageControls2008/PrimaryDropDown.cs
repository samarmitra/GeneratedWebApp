using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using System.Collections.Specialized;

namespace PrimaryPageControls2008
{
	/// <summary>
	/// Summary description for PrimaryTextBox.
	/// </summary>
	[//DefaultProperty("Text"), 
	ToolboxData("<{0}:PrimaryDropDown runat=server></{0}:PrimaryDropDown>")]
    public class PrimaryDropDown : System.Web.UI.WebControls.DropDownList, IPostBackDataHandler, IPostBackEventHandler
	{
		private ServerObject.YesNo _isPrimaryKey = ServerObject.YesNo.No;
		private ServerObject.YesNo _saveToDatabase = ServerObject.YesNo.Yes;
		private ServerObject.YesNo _isRequired = ServerObject.YesNo.No;
		private string _propertyName;
		private string _strSavePropertyName = "";
        //gmb29JAN2008
        //Define the SelectedIndexChanged event
        public event EventHandler SelectedIndexChanged;
		[Bindable(true), 
		Category("Appearance"), 
		DefaultValue("")] 
		public ServerObject.YesNo IsPrimaryKey 
		{
			get {return _isPrimaryKey;}
			set	{_isPrimaryKey = value;}
		}
		public ServerObject.YesNo SaveToDatabase 
		{
			get {return _saveToDatabase;}
			set	{_saveToDatabase = value;}
		}
		public ServerObject.YesNo IsRequired 
		{
			get {return _isRequired;}
			set	{_isRequired = value;}
		}
		public string PropertyName 
		{
			get {return _propertyName;}
			set	{_propertyName = value;}
		}
		public string SavePropertyName
		{
			get {return _strSavePropertyName;}
			set {_strSavePropertyName = value;}
		}
		#region constructors
		public PrimaryDropDown():base()
		{
		}
		#endregion
		protected override void OnPreRender (EventArgs e)
		{
			 Page.RegisterRequiresPostBack(this);
		}
		/// <summary> 
		/// Render this control to the output parameter specified.
		/// </summary>
		/// <param name="output"> The HTML writer to write out to </param>
		protected override void Render(HtmlTextWriter output)
		{
			base.Render(output);
		}
		public virtual bool LoadPostData(string postDataKey, 
			NameValueCollection postCollection) 
		{

			String presentValue = "";
			String postedValue = postCollection[postDataKey];

			if (presentValue == null || !presentValue.Equals(postedValue)) 
			{
				this.SelectedValue = postedValue;
			}
			return false;
		}
        // gmb29JAN2008
        //Invoke delegates registered with the SelectedIndexChanged event.
        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            if (SelectedIndexChanged != null)
            {
                SelectedIndexChanged(this, e);
            }
        }
        // gmb29JAN2008
        // Define the method of IPostBackEventHandler that raises change events.
        public void RaisePostBackEvent(string eventArgument)
        {
            OnSelectedIndexChanged(new EventArgs());
        }
		public virtual void RaisePostDataChangedEvent() 
		{
			//			OnTextChanged(EventArgs.Empty);
		}
	}
}
