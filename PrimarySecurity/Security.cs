using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Diagnostics;
using PrimaryPageControls2008;
using System.Net;

/// <summary>
/// Summary description for Security
/// </summary>
namespace PrimarySecurity
{
    public class Security
    {
        public enum UserType
        {
            SubscriberUser = 1,
            MitraUSUser = 2
        }
        public enum SessionTable
        {
            FunctionsAllowed = 1,
            GroupsUserBelongsTo = 2,
            AllSecuredFunctions =3
        }

        public Security()
        {
        }

        public Security(UsersItem uItem)
        {
            SecLogin sec = new SecLogin();
            sec.AddLoginObjectsToSession(uItem);
        }

        //~Security()
        //{
        //    ClearSecurityObjectsFromSession();
        //}

        /// <summary>
        /// checks to see if the function is secured. Secured functions must exist
        /// in the SecFunction table. The session object has that table.
        /// </summary>
        /// <param name="function"></param>
        /// <param name="page"></param>
        /// <returns></returns>
        public bool isSecuredFunction(string function)
        {
            try
            {
                string search = "FunctionNameShort='" + function + "'";
                DataTable dt = (DataTable)HttpContext.Current.Session["AllSecuredFunctions"];
                if (dt != null && dt.Select(search).Length == 1)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }

        public bool isSecuredFunction(long function)
        {
            try
            {
                string search = "SecFunctionId=" + function.ToString();
                DataTable dt = (DataTable)HttpContext.Current.Session["AllSecuredFunctions"];
                if (dt != null && dt.Select(search).Length == 1)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }

        /// <summary>
        /// checks to see if the secured function passed in exists in the list of functions
        /// that the user has rights to
        /// </summary>
        /// <param name="function"></param>
        /// <param name="page"></param>
        /// <returns></returns>
        public bool isSecuredFunctionInFunctionsAllowed(string function)
        {
            try
            {
                string search = "FunctionNameShort='" + function + "'";
                DataTable dt = (DataTable)HttpContext.Current.Session["FunctionsAllowed"];
                if (dt.Select(search).Length == 1)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }
        
        public bool isSecuredFunctionInFunctionsAllowed(long function)
        {
            try
            {
                string search = "SecFunctionId=" + function.ToString();
                DataTable dt = (DataTable)HttpContext.Current.Session["FunctionsAllowed"];
                if (dt.Select(search).Length == 1)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }

        public static bool UserHasAccess(string function)
        {
            try
            {
                Security sec = new Security();
                if (sec.isSecuredFunction(function))
                    return sec.isSecuredFunctionInFunctionsAllowed(function);
                else
                    return false;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }
        public static bool UserHasAccess(long function)
        {
            try
            {
                Security sec = new Security();
                if (sec.isSecuredFunction(function))
                    return sec.isSecuredFunctionInFunctionsAllowed(function);
                else
                    return false;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }
        /// <summary>
        /// Check to see if user has access to page passed in
        /// </summary>
        /// <param name="function"></param>
        /// <param name="page"></param>
        /// <returns></returns>
        public static bool UserHasAccess(Page page)
        {
            try
            {
                string function = GetFunction(page);
                Security sec = new Security();
                if (sec.isSecuredFunction(function))
                    return sec.isSecuredFunctionInFunctionsAllowed(function);
                else
                    return true;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.ShowErrorPage);
                return false;
            }
        }

        private static string GetFunction(Page page)
        {
            string function = page.Request.FilePath;
            string[] arr = function.Split('/');
            if (arr.Length > 2)
            {
                function = "/" + arr[arr.Length - 2] + "/" + arr[arr.Length - 1];
            }
            return function;
        }

        public static bool UserHasAccess()
        {
            try
            {
                Page page = (Page)HttpContext.Current.Handler;
                string function = page.Request.FilePath;
                Security sec = new Security();
                if (sec.isSecuredFunction(page.Request.FilePath))
                    return sec.isSecuredFunctionInFunctionsAllowed(function);
                else
                    return true;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.ShowErrorPage);
                return false;
            }
        }

        /////// <summary>
        /////// Adds the security tables for a user to session.
        /////// </summary>
        /////// <param name="uitem"></param>
        ////public void AddSecurityObjectsToSession(UsersItem uitem)
        ////{
        ////    ClearSecurityObjectsFromSession();

        ////    SecGroupUserList sList = new SecGroupUserList();
        ////    sList.Item.UsersId = uitem.UsersId;
        ////    DataTable dt = sList.GetDataSet(SecGroupUserList.LoadOption.ByFunctionsAllowed).Tables[0];
        ////    HttpContext.Current.Session.Add("FunctionsAllowed", dt);

        ////    //groups user belongs to
        ////    dt = sList.GetDataSet(SecGroupUserList.LoadOption.ByDistinctGroups).Tables[0];
        ////    HttpContext.Current.Session.Add("GroupsuserBelongsTo", dt);

        ////    SecFunctionList sfList = new SecFunctionList();
        ////    dt = sfList.GetDataSet(SecFunctionList.LoadOption.LoadAll).Tables[0];
        ////    HttpContext.Current.Session.Add("AllSecuredFunctions", dt);
        ////}

        /// <summary>
        /// Deletes a user's security tables from a session.
        /// </summary>
        public void ClearSecurityObjectsFromSession()
        {
            HttpContext.Current.Session.Remove("FunctionsAllowed");
            HttpContext.Current.Session.Remove("GroupsuserBelongsTo");
            HttpContext.Current.Session.Remove("AllSecuredFunctions");
        }

        /// <summary>
        /// Method for getting a Security table using an enumerator
        /// </summary>
        /// <param name="sessionTable"></param>
        /// <returns></returns>
        public DataTable GetSecurityObjectFromSession(SessionTable sessionTable)
        {
            DataTable dt = null;
            switch(sessionTable)
            {
                case SessionTable.FunctionsAllowed:
                    dt = (DataTable)HttpContext.Current.Session["FunctionsAllowed"];
                    break;
                case SessionTable.GroupsUserBelongsTo:
                    dt = (DataTable)HttpContext.Current.Session["GroupsuserBelongsTo"];
                    break;
                case SessionTable.AllSecuredFunctions:
                    dt = (DataTable)HttpContext.Current.Session["AllSecuredFunctions"];
                    break;
            }
            return dt;
        }

        /// <summary>
        /// Method for updating the sessionid of a user moving between projects
        /// SEG 1/14/09
        /// </summary>
        /// <param name="OldSessionId"></param>
        /// <param name="NewSessionId"></param>
        public static void TransferSession(string OldSessionId, string NewSessionId)
        {
            try
            {
                UsersItem uItem = new UsersItem();
                uItem.SessionId = OldSessionId;
                uItem.Load(UsersItem.LoadOption.LoadBySessionId);
                if (uItem.Found)
                    UpdateSession(NewSessionId, uItem);
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }
        public static void UpdateSession(string NewSessionId, UsersItem uItem)
        {
            try
            {
                uItem.SessionId = NewSessionId;
                uItem.Save(UsersItem.SaveOption.SaveRow);
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
                throw ce;
            }
        }

        #region Code associated with the login Remember Me feature
        public static void RememberMe(string username, string p)
        {
            //mu=username, md=password

            HttpCookie user = new HttpCookie("mu", username);
            user.Expires = DateTime.Now.AddDays(365);
            HttpContext.Current.Response.Cookies.Add(user);
            
            HttpCookie pwd = new HttpCookie("md", p);
            pwd.Expires = DateTime.Now.AddDays(365);
            HttpContext.Current.Response.Cookies.Add(pwd);
        }

        public static void LoadMe(ref string username, ref string p)
        {
            //mu=username, md=password
            HttpCookieCollection cookies = HttpContext.Current.Request.Cookies;
            if (cookies != null)
            {
                HttpCookie user = cookies["mu"];
                if (user != null)
                {
                    username = user.Value;

                    HttpCookie pwd = cookies["md"];
                    if (pwd != null)
                    {
                        p = pwd.Value;
                    }
                }
            }
        }
        public static void RemoveMe()
        {
            HttpContext.Current.Session.Clear();

            HttpCookieCollection cookies = HttpContext.Current.Request.Cookies;

            if (cookies != null)
            {
                cookies.Remove("mu");
                cookies.Remove("md");
            }
            HttpContext.Current.Response.Cookies["mu"].Expires = DateTime.Now.AddDays(-365);
            HttpContext.Current.Response.Cookies["md"].Expires = DateTime.Now.AddDays(-365);
        }
        #endregion
    }
}
