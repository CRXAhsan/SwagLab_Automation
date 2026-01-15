using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace SwagLab_Automation.Utilities
{

    public class ConfigReader
    {
        public static string AppUrl => "https://www.saucedemo.com";

        public static string GetTestData(string userType, string key)
        {
            var json = File.ReadAllText("TestData/LoginData.json");
            JObject data = JObject.Parse(json);
            return data[userType][key].ToString();
        }
    }
}
