using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Diagnostics;

namespace PrimaryPageControls2008
{
    public static class PPCCommon
    {
        public static void TrackSessionStats(Page page, long usersId)
        {
            try
            {
                SessionStatsItem sItem = new SessionStatsItem();
                sItem.SessionStatsId = -1;
                sItem.SessionId = page.Session.SessionID;
                sItem.IPAddress = page.Request.ServerVariables["REMOTE_ADDR"].ToString();
                sItem.Browser = page.Request.ServerVariables["HTTP_USER_AGENT"].ToString();
                sItem.InsertDateTime = System.DateTime.Now;
                sItem.UsersId = usersId;
                sItem.Save(SessionStatsItem.SaveOption.SaveRow);
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, page, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.ExtremelySevere);
            }
        }
    }
}
