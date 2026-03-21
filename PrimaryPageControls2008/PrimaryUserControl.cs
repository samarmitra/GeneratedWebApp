using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Collections;
using System.Web;

namespace PrimaryPageControls2008
{
    public abstract class PrimaryUserControl : UserControl
    {
        public enum ContentMode
        {
            Private = 1,
            Public = 2,
            PublicView = 3
        }
        #region Private Variables
        private string _PrimaryId = "";
        private string _Keywords = "";
        private PrimaryUpdateable _UpdateableItem;
        private PrimaryUpdateable.PrimaryUpdateMethod _UpdateMethod = PrimaryUpdateable.PrimaryUpdateMethod.Keywords;
        #endregion

        #region Public Variables
        public string PrimaryId
        {
            get { return (_PrimaryId == "" ? this.ID : _PrimaryId); }
            set { _PrimaryId = value; this.ID = value; }
        }
        public string Keywords
        {
            get { return _Keywords; }
            set { _Keywords = value; }
        }
        public PrimaryUpdateable.PrimaryUpdateMethod UpdateMethod
        {
            get { return _UpdateMethod; }
            set { _UpdateMethod = value; }
        }
        public PrimaryUpdateable UpdateableItem
        {
            get { return _UpdateableItem; }
        }
        #endregion

        #region Constructor
        public PrimaryUserControl()
        {
        }
        #endregion

        #region Methods
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            this._UpdateableItem = new PrimaryUpdateable(this.UpdateMethod, this.Keywords, this.UniqueID);
            CacheControl();
        }

        private void CacheControl()
        {
            AddToUpdateable();
        }
        private void AddToUpdateable()
        {
            Hashtable ctrls = (Hashtable)(Page.Session["PrimaryCore_Update"] ?? new Hashtable());
            ctrls[PrimaryId] = this._UpdateableItem;
            Page.Session["PrimaryCore_Update"] = ctrls;
        }
        public virtual void Update(UpdateEventArgs args)
        {
        }
        #endregion

        #region ShowControl Related Code

        public virtual void ShowControl(string grd, string de)
        {
        }

        public virtual void ShowControl(string grd, string de, long loadId)
        {
        }
        #endregion

        #region SectionContent

        public virtual ContentMode GetContentMode()
        {
            bool loggedIn = bool.Parse((HttpContext.Current.Session["LoggedIn"] ?? false).ToString());
            if (loggedIn)
                return ContentMode.Private;
            else
                return ContentMode.Public;
        }

        public virtual ContentMode GetContentMode(ContentMode requestedContent)
        {
            bool loggedIn = bool.Parse((HttpContext.Current.Session["LoggedIn"] ?? false).ToString());
            if (!loggedIn)
                return ContentMode.Public;
            else
                return ContentMode.Public;
        }
        #endregion

    }

}