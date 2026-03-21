using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PrimaryPageControls2008
{
	/// <summary>
	/// Summary description for UserGroupPermissionList.
	/// </summary>
	public class UserGroupPermissionList:PrimaryList
	{
		public struct PermissionDetail
		{
			public long FunctionId;
			public string FunctionName;
			public string UserName;
			public long UserId;
		}
		private string _userName;
		private long _userId;
		public UserGroupPermissionList()
		{
			UserName = "";
			UserId = 0;			
		}

		public UserGroupPermissionList(string uName, long uId)
		{
			UserName = uName;
			UserId = uId;
		}
		public string UserName
		{
			get {return _userName;}
			set {_userName = value;}
		}
		public long UserId
		{
			get {return _userId;}
			set {_userId = value;}
		}

		//return a dataset containing permission list for this user
		public void loadPermissionList(long userId)
		{
			SqlConnection objConnection = new SqlConnection(ConfigurationSettings.AppSettings["SCRS"]);
			SqlCommand objCommand = new SqlCommand("spGetUserPermissionList", objConnection);
			
			// Mark the Command as a SPROC
			objCommand.CommandType = CommandType.StoredProcedure;

			// Add Parameters to SPROC
			SqlParameter paramUserId = new SqlParameter("@PersonID", SqlDbType.Int);
			paramUserId.Value = userId;
			objCommand.Parameters.Add(paramUserId);

			//open database connection
			objConnection.Open();
			
			//create a new dataset and fill a table in the dataset
			DataSet dsPermissionList = new DataSet();
			SqlDataAdapter adapter = new SqlDataAdapter(objCommand);
			adapter.Fill(dsPermissionList, "PermissionList");

			//close the connection
			objConnection.Close();
			
			DataTable dt = dsPermissionList.Tables["PermissionList"];
			for (int lngCounter = 0; lngCounter < dt.Rows.Count; lngCounter++)
			{
				PermissionDetail permissionDetail = new PermissionDetail();
				permissionDetail.FunctionId = Convert.ToInt16(dt.Rows[lngCounter]["FunctionId"]);
				permissionDetail.FunctionName = Convert.ToString(dt.Rows[lngCounter]["FunctionName"]);
				base.Add(permissionDetail, lngCounter);
			}
		}

		public static bool isUserAllowedThisFunction(long userId, long functionId)
		{
			SqlConnection objConnection = new SqlConnection(ConfigurationSettings.AppSettings["DBCnnString"]);
			SqlCommand objCommand = new SqlCommand("spGetIsUserAllowedThisFunction", objConnection);
			
			// Mark the Command as a SPROC
			objCommand.CommandType = CommandType.StoredProcedure;

			// Add Parameters to SPROC
			SqlParameter paramQryOption = new SqlParameter("@QryOption", SqlDbType.Int);
			paramQryOption.Value =  GlobalConsts.QRY_OPT_IS_USER_ALLOWED_THIS_FUNCTION;
			objCommand.Parameters.Add(paramQryOption);

			SqlParameter paramUserId = new SqlParameter("@PersonID", SqlDbType.Int);
			paramUserId.Value = userId;
			objCommand.Parameters.Add(paramUserId);

			SqlParameter paramFunctionId = new SqlParameter("@FunctionId", SqlDbType.Int);
			paramFunctionId.Value = functionId;
			objCommand.Parameters.Add(paramFunctionId);

			//open database connection
			objConnection.Open();
			
			//create a new dataset and fill a table in the dataset
			DataSet dsPermissionList = new DataSet();
			SqlDataAdapter adapter = new SqlDataAdapter(objCommand);
			adapter.Fill(dsPermissionList, "PermissionList");

			//close the connection
			objConnection.Close();
			
			DataTable dt = dsPermissionList.Tables["PermissionList"];
			
			//check to find out is any row was returened
			//if rows returned that means the user has rights to the 
			//functionId passed in. A row count of zero indicates
			//that the user has no rights
			if (dt.Rows.Count > 0)
				return true;
			else
				return false;
		}
	}
}
