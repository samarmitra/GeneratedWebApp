using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;

namespace PrimaryPageControls2008
{
	/// <summary>
	/// Summary description for PrimaryTextBox.
	/// </summary>
	[//DefaultProperty("Text"), 
		ToolboxData("<{0}:PrimaryTextBox runat=server></{0}:PrimaryTextBox>")]
	public class PrimaryTextBox : System.Web.UI.WebControls.TextBox
	{
		public PrimaryTextBox()
		{
			this.EnableViewState = true;
		}
		#region private vars
		private string text;
		private ServerObject.YesNo _isPrimaryKey = ServerObject.YesNo.No;
        private ServerObject.YesNo _isSearchBox = ServerObject.YesNo.No;
		private ServerObject.YesNo _saveToDatabase = ServerObject.YesNo.Yes;
		private ServerObject.YesNo _isRequired = ServerObject.YesNo.No;
		private ServerObject.PrimaryTextFormat _textFormat = ServerObject.PrimaryTextFormat.PlainText;
		private string _propertyName;
		private string _strSavePropertyName = "";
		#endregion

		[Bindable(true), 
		Category("Appearance"), 
		DefaultValue("")] 	

		#region Public Properties
		public override string Text 
		{
			//get {return text;}
			//set	{text = value;}
			get
			{
				return ServerObject.GetFormattedString(this.TextFormat, base.Text);
			}
			set
			{
				base.Text = value;
				//ViewState["PrimaryTextBox"] = value;
			}

		}
		public ServerObject.YesNo IsPrimaryKey 
		{
			get {return _isPrimaryKey;}
			set	{_isPrimaryKey = value;}
		}
        public ServerObject.YesNo IsSearchBox
        {
            get { return _isSearchBox; }
            set { _isSearchBox = value; }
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
		public  ServerObject.PrimaryTextFormat TextFormat
		{
			get {return _textFormat;}
			set	{_textFormat = value;}
		}
		public string SavePropertyName
		{
			get {return _strSavePropertyName;}
			set {_strSavePropertyName = value;}
		}
		#endregion

		/// <summary> 
		/// Render this control to the output parameter specified.
		/// </summary>
		/// <param name="output"> The HTML writer to write out to </param>
		protected override void Render(HtmlTextWriter output)
		{
            if (this.IsRequired == ServerObject.YesNo.Yes)
                output.AddAttribute("required", "true");
			base.Render(output);
		}

	}
}
