using System;

public class UpdateEventArgs:EventArgs
{
    #region Enumerators
    public enum PrimaryUpdateMethod
    {
        Keyword,
        All
    }
    #endregion

    #region Private Variables
    private string _CommandName;
    private object _CommandArgument;
    private string _Keyword;
    private PrimaryUpdateMethod _UpdateMethod = PrimaryUpdateMethod.Keyword;
    #endregion 

    #region Public Variables
    public string CommandName
    {
        get { return _CommandName; }
        set { _CommandName = value; }
    }
    public object CommandArgument
    {
        get { return _CommandArgument; }
        set { _CommandArgument = value; }
    }
    public string Keyword
    {
        get { return _Keyword; }
        set { _Keyword = value; }
    }
    public PrimaryUpdateMethod UpdateMethod
    {
        get { return _UpdateMethod; }
        set { _UpdateMethod = value; }
    }
    #endregion

    #region Constructors
    public UpdateEventArgs()
	{
        this.UpdateMethod = PrimaryUpdateMethod.All;
    }
    public UpdateEventArgs(string Keyword)
    {
        this.Keyword = Keyword;
    }
    public UpdateEventArgs(string Keyword, string CommandName, object CommandArgument)
    {
        this.Keyword = Keyword;
        this.CommandName = CommandName;
        this.CommandArgument = CommandArgument;
    }
    public UpdateEventArgs(string CommandName, object CommandArgument)
    {
        this.UpdateMethod = PrimaryUpdateMethod.All;
        this.CommandName = CommandName;
        this.CommandArgument = CommandArgument;
    }
    #endregion
}
