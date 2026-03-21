using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

public class PrimaryUpdateable
{
    #region enumerator
    public enum PrimaryUpdateMethod
    {
        Always,
        Never,
        Keywords
    }
    #endregion

    #region Private Variables
    private PrimaryUpdateMethod _UpdateMethod;
    private string _Keywords = "";
    private string _UniqueId;
    #endregion

    #region Pubilc Variables
    public PrimaryUpdateMethod UpdateMethod
    {
        get { return _UpdateMethod; }
        set { _UpdateMethod = value; }
    }
    public string Keywords
    {
        get { return _Keywords; }
        set { _Keywords = value; }
    }
    public string UniqueId
    {
        get { return _UniqueId; }
        set { _UniqueId = value; }
    }
    #endregion

    #region Constructor
    public PrimaryUpdateable()
    {
    }
    public PrimaryUpdateable(PrimaryUpdateMethod updateMethod, string Keywords, string UniqueId)
    {
        this.UpdateMethod = updateMethod;
        this.Keywords = Keywords;
        this.UniqueId = UniqueId;
    }
    #endregion
}
