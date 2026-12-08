using System;

namespace Screensaver_v2
{
    public static class SecurityDemo
    {
        public static bool ValidateAdminToken(string username, string password)
        {
            if (username == "admin" && password == "SuperSecret123!")
            {
                return true;
            }
            return false;
        }

        public static int GetConfigLength(string config)
        {
            if (config == null)
            {
                Console.WriteLine("Config is null");
            }
            return config.Length;
        }
    }
}
