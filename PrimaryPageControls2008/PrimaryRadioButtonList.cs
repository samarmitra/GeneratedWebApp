using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;

namespace PrimaryPageControls2008
{
	/// <summary>
	/// Summary description for PrimaryRadioButtonList.
	/// </summary>
	[DefaultProperty("Text"), 
		ToolboxData("<{0}:PrimaryRadioButtonList runat=server></{0}:PrimaryRadioButtonList>")]
	public class PrimaryRadioButtonList : System.Web.UI.WebControls.RadioButtonList
	{
		private ServerObject.YesNo _isPrimaryKey = ServerObject.YesNo.No;
		private ServerObject.YesNo _saveToDatabase = ServerObject.YesNo.Yes;
		private ServerObject.YesNo _isRequired = ServerObject.YesNo.No;
		private string _propertyName;
		private string _strSavePropertyName = "";
	
		[Bindable(true), 
		Category("Appearance"), 
		DefaultValue("")] 
		#region Public Properties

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
		#endregion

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
