using System.Data;
using System.Data.SqlClient;
using PrimaryPageControls2008;

namespace PrimarySecurity
{
    static class SecurityKey
    {
        private enum QueryOption
        {
            ByAll = 1,
            ById = 2
        }

        private enum SecurityKeyId
        {
            AutoLogin = 1,
            PasswordReset = 2,
            Miscellaneous = 3
        }

        public static DataTable GetAll()
        {
            string query = "dbo.spGetSecurityKey";

            SqlParameter[] spArr = new SqlParameter[]
            {
                new SqlParameter("@QueryOption", QueryOption.ByAll) { SqlDbType = SqlDbType.Int }
            };

            return GetData(query, spArr);
        }

        public static DataTable GetAutoLogin()
        {
            string query = "dbo.spGetSecurityKey";

            SqlParameter[] spArr = new SqlParameter[]
            {
                new SqlParameter("@QueryOption", QueryOption.ById) { SqlDbType = SqlDbType.Int },
                new SqlParameter("@SecurityKeyId", SecurityKeyId.AutoLogin) { SqlDbType = SqlDbType.Int }
            };

            return GetData(query, spArr);
        }

        public static DataTable GetPasswordReset()
        {
            string query = "dbo.spGetSecurityKey";

            SqlParameter[] spArr = new SqlParameter[]
            {
                new SqlParameter("@QueryOption", QueryOption.ById) { SqlDbType = SqlDbType.Int },
                new SqlParameter("@SecurityKeyId", SecurityKeyId.PasswordReset) { SqlDbType = SqlDbType.Int }
            };

            return GetData(query, spArr);
        }

        public static DataTable GetMiscellaneous()
        {
            string query = "dbo.spGetSecurityKey";

            SqlParameter[] spArr = new SqlParameter[]
            {
                new SqlParameter("@QueryOption", QueryOption.ById) { SqlDbType = SqlDbType.Int },
                new SqlParameter("@SecurityKeyId", SecurityKeyId.Miscellaneous) { SqlDbType = SqlDbType.Int }
            };

            return GetData(query, spArr);
        }

        private static DataTable GetData(string query, SqlParameter[] spArr)
        {
            AppSettings appSettings = new AppSettings();
            appSettings.LoadSettings();

            using (SqlConnection conn = new SqlConnection(appSettings.DBCnnString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddRange(spArr);

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    using (DataTable dataTable = new DataTable())
                    {
                        sda.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }
    }
}
