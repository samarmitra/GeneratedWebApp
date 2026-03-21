using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace PrimaryPageControls2008
{
    public class PrimaryGridView : System.Web.UI.WebControls.GridView
    {

        protected override void Render(HtmlTextWriter writer)
        {
            this.PrepareControlHierarchy();
            this.RenderContents(writer);
        }

    }
}
