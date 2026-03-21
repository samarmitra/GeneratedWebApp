using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Web;
using PrimaryPageControls2008;
using System.Diagnostics;
using System.Data;
using MedSuitesLib;
namespace PrimarySecurity
{
    public class SecLogin
    {
        private Security _Security;
        public Security Security
        {
            get { return _Security; }
            set { _Security = value; }
        }

        public SecLogin() { }
        public SecLogin(string UserName, string Password, out UsersItem uItem)
        {
            bool Success = TryLogin(UserName, Password, out uItem);
            FinishLogin(Success, uItem);
        }
        public SecLogin(string UserName, string Password, out UsersItem uItem, out bool Success)
        {
            Success = TryLogin(UserName, Password, out uItem);
            FinishLogin(Success, uItem);
        }

        private bool TryLogin(string UserName, string Password, out UsersItem uItem)
        {
            uItem = new UsersItem();
            try
            {
                uItem.Username = UserName;
                uItem.Load(UsersItem.LoadOption.ByUserNameForWebsite);

                return uItem.Found && (string.Equals(Password, uItem.Password) || PasswordHash.ValidatePasswordHash(Password, uItem.Password));
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }
            return false;
        }
        private void FinishLogin(bool Success, UsersItem uItem)
        {
            try
            {
                this.Security = new Security();
                if (Success)
                {
                    uItem.Touch();
                    ClearLoginObjectsFromSession();
                    AddLoginObjectsToSession(uItem);
                    PrimaryPageControls2008.PPCCommon.TrackSessionStats((System.Web.UI.Page)HttpContext.Current.Handler, uItem.UsersId);
                }
                else
                {
                    this.Security.ClearSecurityObjectsFromSession();
                    ClearLoginObjectsFromSession();
                }
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }
        }

        public void AddLoginObjectsToSession(UsersItem uItem)
        {
            try
            {
                HttpContext.Current.Session["LoggedIn"] = "true";
                HttpContext.Current.Session["UsersId"] = uItem.UsersId;
                HttpContext.Current.Session["Username"] = uItem.Username;
                HttpContext.Current.Session["UserObject"] = uItem;
                AddSecurityObjectsToSession(uItem);
                
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }
        }
        /// <summary>
        /// These security objects in session are then used by the loginstatus control and other classes
        /// to find if user has access rights
        /// </summary>
        /// <param name="uitem"></param>
        private void AddSecurityObjectsToSession(UsersItem uitem)
        {
            try
            {
                SecGroupUserList sList = new SecGroupUserList();
                sList.Item.UsersId = uitem.UsersId;
                DataTable dt = sList.GetDataSet(SecGroupUserList.LoadOption.ByFunctionsAllowed).Tables[0];
                HttpContext.Current.Session["FunctionsAllowed"] = dt;

                //groups user belongs to
                dt = sList.GetDataSet(SecGroupUserList.LoadOption.ByDistinctGroups).Tables[0];
                HttpContext.Current.Session["GroupsuserBelongsTo"] = dt;

                SecFunctionList sfList = new SecFunctionList();
                dt = sfList.GetDataSet(SecFunctionList.LoadOption.LoadAll).Tables[0];
                HttpContext.Current.Session["AllSecuredFunctions"] = dt;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }



        }

        
           
        private void ClearLoginObjectsFromSession()
        {
            try
            {
                HttpContext.Current.Session.Remove("LoggedIn");
                HttpContext.Current.Session.Remove("UsersId");
                HttpContext.Current.Session.Remove("Username");
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.HighSeverity);
            }
        }
    }
}
