using IWshRuntimeLibrary;
using Microsoft.Win32;
using System.Diagnostics;

namespace OptimateConfigurationApp
{
    public class Functions
    {
        public static void newLine (TextBox textBox, string line)
        {
            textBox.AppendText(Environment.NewLine);
            textBox.AppendText(line);
        }
        public class RegEdit
        {
            public static string modifyItem(RegistryKey baseKey, string keyPath, string itemName, object itemValue, bool createValue = false, RegistryValueKind itemType = RegistryValueKind.Unknown, bool createKey = false)
            {
                try
                {
                    if (createKey)
                    {   // check if key should be created
                        baseKey.CreateSubKey(keyPath, true);
                    }
                    RegistryKey? subKey = baseKey.OpenSubKey(keyPath, true);        // try open subkey
                    if (subKey != null)
                    {   // check if subkey exists
                        string[] items = subKey.GetValueNames();                    // if subkey exists get all items
                        items = items.Select(s => s.ToLowerInvariant()).ToArray();  // set all items to lowercase
                        if ((createValue) || (items.Contains(itemName.ToLowerInvariant())))
                        {   // check if value already exists or should be created
                            subKey.SetValue(itemName, itemValue, itemType);
                            return $"Registry value {itemName} changed at {keyPath}.";
                        }
                        else
                        {
                            return $"Registry value {itemName} not found at {keyPath}.";
                        }
                    }
                    else
                    {
                        return $"Subkey {keyPath} not found.";
                    }
                }
                catch(Exception ex)
                {
                    return $"Unknown error occurred while modifying the registry:{Environment.NewLine} | {baseKey} | {keyPath} | {Environment.NewLine} | {itemName} | {itemValue} | {itemType} | {Environment.NewLine} | {createValue} | {createKey} | {Environment.NewLine} | {ex} | ";
                }
            }
            public static string getItem(string path, string name)
            {
                return (Registry.GetValue(path.ToLowerInvariant(), name.ToLowerInvariant(), "") ?? "").ToString()!;
            }
            public static string deleteItem(RegistryKey baseKey, string keyPath, string itemName)
            {
                try
                {
                    RegistryKey? subKey = baseKey.OpenSubKey(keyPath.ToLowerInvariant(), true);
                    if (subKey != null)
                    {
                        string[] items = subKey.GetValueNames();
                        items = items.Select(s => s.ToLowerInvariant()).ToArray();
                        if (items.Contains(itemName.ToLowerInvariant()))
                        {
                            subKey.DeleteValue(itemName);
                            return $"Registry item {itemName} deleted.";
                        }
                        else
                        {
                            return $"Registry item {itemName} not found. Skipping delete.";
                        }
                    }
                    else
                    {
                        string path = Path.Combine(baseKey.ToString(), keyPath);
                        return $@"Registry subkey not found at path {path}. Skipping delete.";
                    }
                }
                catch(Exception ex)
                {
                    return $"Unknown error occurred while attempting to delete registry:{Environment.NewLine} | {baseKey} | {keyPath} | {itemName} | {Environment.NewLine} | {ex} | ";
                }
            }
            public static string deleteKey(RegistryKey baseKey, string keyPath)
            {
                try
                {
                    baseKey.DeleteSubKeyTree(keyPath.ToLowerInvariant(), true);
                    string path = Path.Combine(baseKey.ToString(), keyPath);
                    return $"Subkey {path} and all child items deleted.";
                }
                catch(Exception ex)
                {
                    return $"An unknown error occurred while attempting to delete the registry key:{Environment.NewLine} | {baseKey} | {keyPath} | {Environment.NewLine} | {ex} | ";
                }
            }
        }
        public static string createShortcut(string srcPath, string dstPath, string srcName, string dstName, string description = "")
        {
            try
            {
                var shell = new WshShell();
                dstName = Path.GetFileNameWithoutExtension(dstName) + ".lnk";
                string fullSrc = Path.Combine(srcPath, srcName);
                string fullDst = Path.Combine(dstPath, dstName);
                var shortcut = (IWshShortcut)shell.CreateShortcut(fullDst);
                shortcut.TargetPath = fullSrc;
                shortcut.WorkingDirectory = fullSrc;
                shortcut.Description = description;
                shortcut.Save();
                if (System.IO.File.Exists(fullDst))
                {
                    return $"Shortcut for {dstName} created successfully.";
                }
                else
                {
                    throw new Exception();
                }
            }
            catch(Exception ex)
            {
                return $"An unknown error occurred while attmpting to create the shortcut:{Environment.NewLine} | {srcPath} | {srcName} | {Environment.NewLine} | {dstPath} | {dstName} | {Environment.NewLine} | {ex} | ";
            }
        }
        public static string installMsi(string appName, string msiName, string appDirectory, string arguments, bool installApp)
        {
            string msiLocation = Directory.GetCurrentDirectory();
            string fullInstallPath = Path.Combine(appDirectory, appName);
            try
            {
                if (!System.IO.File.Exists(fullInstallPath))
                {
                    string msiFullPath;
                    string[] fileList = Directory.GetFiles(msiLocation, msiName, SearchOption.AllDirectories);
                    if (fileList != null)
                    {
                        msiFullPath = fileList[0];
                    }
                    else
                    {
                        throw new FileNotFoundException("Installer Not Found.");
                    }

                    Process p = new();
                    p.StartInfo.FileName = msiFullPath;
                    p.StartInfo.Arguments = arguments;
                    p.StartInfo.UseShellExecute = true;
                    p.Start();
                    p.WaitForExit();

                    if (Path.Exists(fullInstallPath))
                    {
                        return $"{appName} installed successfully.";
                    }
                    else
                    {
                        throw new FileNotFoundException($"Installation failed. {appName} not found in {appDirectory}");
                    }
                }
                else
                {
                    return $"{appName} already installed.";
                }
            }
            catch (Exception ex)
            {
                return $"An unknown error occurred while attmpting to install the program:{Environment.NewLine} | {fullInstallPath} | {Environment.NewLine} | {msiName} | {msiLocation} | {Environment.NewLine} | {ex} | ";
            }
        }
        public static void ExtractFiles()
        {
            try
            {
                var assy = Assembly.GetExecutingAssembly();
                string[] requiredItems = [
                    "adobe1001.msi",
                    "Data1.cab",
                    "uvnc1381.msi",
                    "windirstat112.exe",
                    "jones.pow",
                    "fonts.zip",
                    "logo_hmi.png",
                    "logo_tablet.png",
                    //"aipscan391.exe",
                    "wireshark426.exe",
                    "ZenonSetup.config",
                    "syspin.exe"
                ];

                foreach (string item in requiredItems)
                {
                    string path = "OptimateConfigurationApp.RequiredFiles." + item;
                    using Stream s = assy.GetManifestResourceStream(path) ?? throw new Exception();
                    using FileStream fs = new(item, FileMode.Create);
                    s.CopyTo(fs);
                }
            }
            catch
            {
                var result = MessageBox.Show("Error retrieving dependencies. Relaunch?", "Critical Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (result == DialogResult.Retry)
                {
                    Application.Restart();
                }
                else
                {
                    exitApp(false, 2);
                }
            }
        }
        public static void exitApp(bool reboot, int code = 0)
        {
            if (reboot)
            {
                ProcessStartInfo process = new()
                {
                    FileName = "cmd",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    Arguments = "/C shutdown -r -f -t 1"
                };
                Process.Start(process);
            }
            else
            {
                Environment.Exit(code);
            }
        }
        public static string psCommand(string command)
        {
            ProcessStartInfo psi = new()
            {
                FileName = "powershell.exe",
                Arguments = $"-Command \"{command}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process process = Process.Start(psi)!;
            process.WaitForExit();
            string output = process.StandardOutput.ReadToEnd();
            string errors = process.StandardError.ReadToEnd();
            Console.WriteLine(output);
            Console.WriteLine(errors);
            if (errors == null)
            {
                return output;
            }
            else
            {
                throw new Exception(errors);
            }
        }
        public static string pinToTaskbar(string filePath, bool pin = true)
        {
            if (!System.IO.File.Exists(filePath))
            {
                string home = Directory.GetCurrentDirectory();
                string exe = "syspin.exe";
                string[] paths = Directory.GetFiles(home, exe);
                string exePath = paths[0];
                string args = "";
                if (pin)
                {
                    args= "c:5386"; // pin to taskbar
                }
                else
                {
                    args = "c:5387"; // unpin from taskbar
                }
                ProcessStartInfo cmd = new()
                {
                    FileName = "cmd",
                    Arguments = $"{exePath} \"{filePath}\" {args}",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using Process process = Process.Start(cmd)!;
                process.WaitForExit();
                string output = process.StandardOutput.ReadToEnd();
                string errors = process.StandardError.ReadToEnd();
                Console.WriteLine(output);
                Console.WriteLine(errors);
                if (errors == null)
                {
                    return output;
                }
                else
                {
                    throw new Exception(errors);
                }
            }
            else
            {
                throw new FileNotFoundException($"Pin of item at {filePath} failed.");
            }
        }
    }
}