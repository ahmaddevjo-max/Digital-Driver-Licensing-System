using DriveCore.Business;
using System;

using System.IO;

using System.Text;
using Microsoft.Win32;
using System.Windows.Forms;
namespace DriveCore.Presentation.Global_Classes
{


    internal static class ClsGlobal
    {
        public static ClsUser currentUser;

        public static bool RememberUsernameAndPassword(string UserNmae, string Password)
        {

            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\LoginData";
            string ValueName1 = "User Name";
            string ValueName2 = "Passworde";

            try
            {

                if (UserNmae != "" && Password != "")
                {
                    Registry.SetValue(KeyPath, ValueName1, UserNmae);
                    Registry.SetValue(KeyPath, ValueName2, Password);

                    return true;
                }
                else
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default))
                    {

                        using (RegistryKey key = baseKey.OpenSubKey(@"SOFTWARE\LoginData", true))
                        {
                            if (key != null)
                            {
                                // Delete the specified value
                                key.DeleteValue(ValueName1, false);
                                key.DeleteValue(ValueName2, false);

                            }
                            else
                            {
                                return false;
                            }


                        }
                        return true;
                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;

            }

        }

        public static bool GetStoredCredential(ref string UserNmae, ref string Passworde)
        {

            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\LoginData";
            string ValueName1 = "User Name";
            string ValueName2 = "Passworde";

            try
            {
               
                UserNmae = Registry.GetValue(KeyPath , ValueName1,null)as string;
                Passworde = Registry.GetValue(KeyPath, ValueName2, null) as string;

                if (UserNmae != null && Passworde != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }


        }



    }

}

