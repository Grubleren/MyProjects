using System;
using Microsoft.Win32;

namespace JH.Applications
{
    public class RegistryEdit
    {
        public static string ReadRegistryEntry(string item)
        {
            RegistryKey rk = Registry.CurrentUser;
            RegistryKey rk1;

            rk1 = rk.OpenSubKey(@"Software\Bruel and Kjaer\User");

            if (rk1 == null)
                return "";

            // Get the data from a specified item in the key.
            return (String)rk1.GetValue(item);
        }

        public static void WriteRegistryKey(string item, string data)
        {
            RegistryKey rk = Registry.CurrentUser;
            RegistryKey rk1;

            rk1 = rk.OpenSubKey(@"Software\Bruel and Kjaer\User", true);

            if (rk1 == null)
            {
                //Key is null so the software has never run on this PC
                rk1 = rk.OpenSubKey(@"Software", true);
                rk1 = rk1.CreateSubKey(@"Bruel and Kjaer\User");
            }

            rk1.SetValue(item, data);
        }

    }
}
