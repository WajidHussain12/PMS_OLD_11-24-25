using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public struct GConst
    {
        public static string USER_TOKEN;
        public static string REQUEST_TOKEN;
        public static int COOKIE_EXPIRY_TIME = 3;
        public static string USER_DETAIL = "USER_DETAIL";
        public static string USER_MENU = "USER_MENU";
        public static string BASE_URL = "";
    }
    public static class PMS_Generic
    {
        public static string ConvertToDBFormate(string date)
        {
            if (!string.IsNullOrEmpty(date))
            {
                char ch = (date.Contains("-")) ? '-' : '/';
                string[] dateArray = date.Split(ch);
                int d = Convert.ToInt32(dateArray[0]);
                int m = Convert.ToInt32(dateArray[1]);
                int y = Convert.ToInt32(dateArray[2]);
                return y + "-" + m + "-" + d;
            }
            else
            {
                return "0001-01-01";
            }
        }
    }
}
