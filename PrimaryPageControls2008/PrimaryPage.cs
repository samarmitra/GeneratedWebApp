using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Collections;

namespace PrimaryPageControls2008
{
    public class PrimaryPage : Page
    {
        protected override void OnPreInit(EventArgs e)
        {
            Hashtable ctrls = (Hashtable)(Page.Session["PrimaryCore_Update"] ?? new Hashtable());
            ctrls.Clear();
            Page.Session["PrimaryCore_Update"] = ctrls;
            base.OnPreInit(e);
        }
        protected override bool OnBubbleEvent(object source, EventArgs args)
        {
            if (args.GetType() == typeof(UpdateEventArgs))
                UpdateControls((UpdateEventArgs)args);
            return base.OnBubbleEvent(source, args);
        }
        private void UpdateControls(UpdateEventArgs args)
        {
            try
            {
                if (Page.Session["PrimaryCore_Update"] != null)
                {
                    Hashtable ctrls = (Hashtable)Page.Session["PrimaryCore_Update"];
                    foreach (DictionaryEntry de in ctrls)
                    {
                        PrimaryUpdateable pu = (PrimaryUpdateable)de.Value;
                        PrimaryUserControl pcu = (PrimaryUserControl)Page.FindControl(pu.UniqueId);
                        if (pcu != null)
                        {
                            if (pcu.UpdateableItem.UpdateMethod != PrimaryUpdateable.PrimaryUpdateMethod.Never)
                            {
                                if (args.UpdateMethod == UpdateEventArgs.PrimaryUpdateMethod.All)
                                    pcu.Update(args);
                                else if (args.UpdateMethod == UpdateEventArgs.PrimaryUpdateMethod.Keyword)
                                    if (pcu.Keywords.Contains(args.Keyword) || pcu.UpdateableItem.UpdateMethod == PrimaryUpdateable.PrimaryUpdateMethod.Always)
                                        pcu.Update(args);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { }
        }
        //[System.Web.Services.WebMethod]
        //public static void ToggleEditMode()
        //{
        //    HttpContext.Current.Session["InEditMode"] = HttpContext.Current.Session["InEditMode"] ?? "0";
        //    HttpContext.Current.Session["InEditMode"] = HttpContext.Current.Session["InEditMode"].ToString() == "0" ? "1" : "0";
        //}

        //[System.Web.Services.WebMethod]
        //public static string GoToPersonnel(string appId)
        //{
        //    //place logic here
        //    DataTable dt = (DataTable)HttpContext.Current.Session["SubscribedAppsByUser"];
            
        //    //string search = "Application='" + appId + "'";
        //    //DataRow [] dr =  dt.Select(search);
        //    //DataRow dr1 = dr[0];
        //    return "/dashboard2.aspx";
            
            
        //    //HttpContext.Current.Response.Redirect(@"http://localhost/MedSuitesApps/Admin/WelcomeApplicationOwner.aspx", false);
        //}
       
    }
}