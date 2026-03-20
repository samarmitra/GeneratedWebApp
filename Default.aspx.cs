using System;
using System.Web.UI;

namespace GeneratedWebApp
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblStatus.Text = $"Ready to receive generated files! Server Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            }
        }
    }
}
