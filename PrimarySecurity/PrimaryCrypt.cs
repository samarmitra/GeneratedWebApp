using System;
using System.Security.Cryptography;
using System.Collections;
using System.Text;
using System.Diagnostics;
using GSACaughtException;


namespace PrimarySecurity
{
    public class PrimaryCrypt
    {
        public enum CryptDirection
        {
            Encrypt,Decrypt
        }
        private static string key = "!#$a5!?9";
        public static string Encrypt(string value)
        {
            Encryption64 enc = new Encryption64();
            return enc.Encrypt(value, key).Replace("+", "XPLSX").Replace("/", "XSLHX").Replace("=", "XEQlX");
        }
        public static string Decrypt(string value)
        {
            if (value != null)
            {
                Encryption64 enc = new Encryption64();
                return enc.Decrypt(value.Replace("XPLSX", "+").Replace("XSLHX", "/").Replace("XEQlX", "="), key);
            }
            else
            {
                return value;
            }
        }
        public static string EncryptQuerystring(string qryString)
        {
            if (qryString != null)
            {
                return HandleQueryString(qryString, CryptDirection.Encrypt);
            }
            else
            {
                return "";
            }
        }
        public static string DecryptQuerystring(string qryString)
        {
            if (qryString != null)
                return HandleQueryString(qryString, CryptDirection.Decrypt);
            else
                return "";
        }
        private static string HandleQueryString(string qryString, CryptDirection dir)
        {
            try
            {
                if (qryString.IndexOf('?') > 0)
                {
                    string[] qrystrings = qryString.Split('?');
                    string newQueryString = qrystrings[0] + "?";
                    string[] keyvaluepairs = qrystrings[1].Split('&');
                    foreach (string keyvalue in keyvaluepairs)
                    {
                        string key = keyvalue.Split('=')[0];
                        string value = "";
                        if (dir == CryptDirection.Decrypt)
                            value = Decrypt(keyvalue.Split('=')[1]);
                        else
                            value = Encrypt(keyvalue.Split('=')[1]);
                        newQueryString += String.Format("{0}={1}&", key, value);
                    }
                    newQueryString = newQueryString.TrimEnd('&');
                    return newQueryString;
                }
                else
                    return qryString;
            }
            catch (Exception ex)
            {
                GSACaughtException.GSACaughtException ce = new GSACaughtException.GSACaughtException(ex, new StackFrame().GetMethod().Name, (long)GSACaughtException.GSACaughtException.GlobalSeverityLevel.ShowErrorPage);
                return "";
            }
        }
    }
}
