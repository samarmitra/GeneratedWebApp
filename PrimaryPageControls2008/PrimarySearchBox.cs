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
    public class PrimarySearchBox : System.Web.UI.WebControls.TextBox
    {
        public PrimarySearchBox()
        {
            this.EnableViewState = true;
        }
        #region private vars
        private string text;

        private ServerObject.YesNo _isExactMatch = ServerObject.YesNo.Yes;
        private string _propertyName;
        private ServerObject.PrimaryTextFormat _textFormat;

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
        public ServerObject.YesNo ExactMatch
        {
            get { return _isExactMatch; }
            set { _isExactMatch = value; }
        }
        public string PropertyName
        {
            get { return _propertyName; }
            set { _propertyName = value; }
        }
        public ServerObject.PrimaryTextFormat TextFormat
        {
            get { return _textFormat; }
            set { _textFormat = value; }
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
