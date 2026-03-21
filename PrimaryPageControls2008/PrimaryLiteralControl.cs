using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;

namespace PrimaryPageControls2008
{
	/// <summary>
	/// Summary description for PrimaryLiteralControl.
	/// </summary>
	[DefaultProperty("PrimaryDefaultText"), 
	ToolboxData("<{0}:PrimaryLiteralControl runat=server></{0}:PrimaryLiteralControl>")]
	public class PrimaryLiteralControl : System.Web.UI.WebControls.Literal
	{
		#region private vars
		private string text;
		private ServerObject.YesNo _isPrimaryKey = ServerObject.YesNo.No;
		private ServerObject.YesNo _saveToDatabase = ServerObject.YesNo.Yes;
		private ServerObject.YesNo _isRequired = ServerObject.YesNo.No;
		private ServerObject.PrimaryTextFormat _textFormat = ServerObject.PrimaryTextFormat.PlainText;
		private string _propertyName;
		private string _strSavePropertyName = "";
		#endregion

		#region Public Properties
		public string PrimaryDefaultText 
		{
			//get {return text;}
			//set	{text = value;}
			get
			{
				switch (TextFormat)
				{
					case ServerObject.PrimaryTextFormat.PlainText:
						return this.Text;
					case ServerObject.PrimaryTextFormat.ShortDate:
						return Convert.ToDateTime(this.Text).ToShortDateString();
					default:
						return text;
				}
			}
			set
			{
				switch (TextFormat)
				{
					case ServerObject.PrimaryTextFormat.PlainText:
						this.Text = value;
						break;
					case ServerObject.PrimaryTextFormat.ShortDate:
						base.Text =  Convert.ToDateTime(value).ToShortDateString();
						break;
					default:
						base.Text = value;						
						break;
				}	
			}
		}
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

		#region public constructors
		public PrimaryLiteralControl()
		{
			this.EnableViewState = true;
		}
		#endregion
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			ViewState["val"] = this.Text;
		}
		[Bindable(true), 
		Category("Appearance"), 
		DefaultValue("")] 

			/// <summary> 
			/// Render this control to the output parameter specified.
			/// </summary>
			/// <param name="output"> The HTML writer to write out to </param>
		protected override void Render(HtmlTextWriter output)
		{
			
			base.Render(output);
		}
	}
}
