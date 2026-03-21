using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using PrimarySecurity;

namespace PrimaryPageControls2008
{
    [//DefaultProperty("Text"), 
        ToolboxData("<{0}:PrimaryButton runat=server></{0}:PrimaryButton>")]
    public class PrimaryButton : System.Web.UI.WebControls.Button
    {

        private string _strSecurityAccess;

        public string SecurityAccess
        {
            get {   return _strSecurityAccess; }
            set 
            {   
                if(UserHasAccess(value))
                    this.Visible = true;
                else
                    this.Visible = false;

                _strSecurityAccess = value; 
            }
            

        }


        protected override void Render(HtmlTextWriter output)
        {
            base.Render(output);
        }

        private bool UserHasAccess(string value)
        {
            long lngVal;
            bool isNumeric = long.TryParse(value, out lngVal);
            if (isNumeric)
                return Security.UserHasAccess(lngVal);
            else
                return Security.UserHasAccess(value);

            return true;
        }

    }
}
