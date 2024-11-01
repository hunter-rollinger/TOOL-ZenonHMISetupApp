using System.IO.Compression;
using Microsoft.Win32;
using NetFwTypeLib;

namespace OptimateConfigurationApp
{
    public enum Devices { invalid, hmi, tablet, other };
    public enum Identification { customer, serialNumber, deviceIP, locale, timezone, geoID };
    public enum Options { fonts, firewall, powerPlan, clearDesktop, autostartZenon, shortcuts, regLockdown, regCustom };
    public enum Applications { zenon, adobe, vnc, windirstat, aipscan, wireshark };

    partial class SetupProgressForm
    {

        public int deviceType;
        public string? deviceIP;
        public string? serialNumber;
        public string? locale;
        public string? timezone;
        public int? geoID;
        public bool testRun;
        public int totalTrue;

        static readonly string home = Directory.GetCurrentDirectory();

        static readonly string zenonArgs = $"/silent CDP_WORKLOADCONFIG_PATH=\"{home}\" CDP_WORKLOAD=\"JonesSetup\"";
        static readonly string zenonHome = @"C:\Program Files\COPA-DATA\zenon Software Platform 12\Engineering";
        static readonly string zenonName = "Zenrt32.exe";
        static readonly string[][] programs = [
            [zenonName, "SoftwarePlatform.exe", zenonHome, zenonArgs],
            [zenonName, "BuildUpdate.exe", zenonHome, "/silent"],
            ["AcroRd32.exe", "AcroRead.msi", @"C:\Program Files (x86)\Adobe\Reader 10.0\Reader", "/quiet"],
            ["vncviewer.exe", "uvnc1381.msi", @"C:\Program Files\uvnc bvba\UltraVnc", "SERVERVIEWER=1 SERVICE=1 PASSWORD=\"tinman\" /quiet"],
            ["windirstat.exe", "windirstat112.exe", @"C:\Program Files (x86)\WinDirStat", "/S"],
            ["ipscan.exe", "aipscan391.exe", @"C:\Program Files\Angry IP Scanner", "/S"],
            ["Wireshark.exe", "wireshark426.exe", @"C:\Program Files\Wireshark", "/S"]
        ];

        public Task autoConfig(bool[] install, bool[] settings, bool[] identity)
        {
            return Task.Run(() =>
            {
                #region install applications

                #region zenon

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region adobe

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region vnc

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region windirstat

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region ip scan

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region wireshark

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion

                #endregion

                #region configure options

                #region fonts

                if (settings[(int)Options.fonts] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Installing Optimate required fonts...");
                    try
                    {
                        ZipFile.ExtractToDirectory($@"{home}\fonts.zip", "fonts", true);

                        string appName = "fontreg.exe";
                        string[] searchResults = Directory.GetFiles(home, appName, SearchOption.AllDirectories);
                        if (string.IsNullOrEmpty(searchResults[0]) == false)
                        {
                            string fontRegPath = searchResults[0];
                            string output = Functions.cmdExecute(fontRegPath, "/copy");
                            Functions.newLine(outputText, output);

                            string[] fonts = Directory.GetFiles(home, "*.ttf", SearchOption.AllDirectories);
                            string path = @$"C:\Windows\Fonts";

                            foreach (string font in fonts)
                            {
                                string name = font.Split("\\").Last();
                                string[] result = Directory.GetFiles(path, name, SearchOption.AllDirectories);
                                if (result.Length != 0 && string.IsNullOrWhiteSpace(searchResults[0]))
                                {
                                    Functions.newLine(outputText, $"Font {name} not installed.", false, true);
                                }
                                else
                                {
                                    Functions.newLine(outputText, $"Font {name} installed.");
                                }
                            }
                        }
                        else
                        {
                            var result = MessageBox.Show("Error retrieving fonts. Continue?", "Error", MessageBoxButtons.OKCancel);
                            if (result == DialogResult.Cancel)
                            {
                                Functions.exitApp(false, 1);
                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        Functions.newLine(outputText, $"Error installing fonts: {ex}", true);
                    }
                }
                
                #endregion
                #region firewall

                if (settings[(int)Options.firewall] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Configuring firewall rules...");
                    try
                    {
                        Type netFwPolicy2Type = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                        INetFwPolicy2 firewall = (INetFwPolicy2)Activator.CreateInstance(netFwPolicy2Type);
                        var rules = firewall.Rules.OfType<INetFwRule>();
                        foreach (INetFwRule rule in rules)
                        {
                            if (rule.Name.Contains("Echo Request"))
                            {
                                rule.Enabled = true;
                                string name = Functions.ResolveIndirectString(rule.Name);
                                if (rule.Enabled == true)
                                {
                                    Functions.newLine(outputText, $"Firewall rule {name} enabled");
                                }
                                else
                                {
                                    Functions.newLine(outputText, $"Firewall rule {name} was not enabled", false, true);
                                }
                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        Functions.newLine(outputText, $"Error configuring Windows Firewall: {ex}", true);
                    }
                }

                #endregion
                #region power plan
                
                if (settings[(int)Options.powerPlan] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Setting up power plan...");
                    try
                    {
                        string[] result = Directory.GetFiles(home, "*.pow", SearchOption.AllDirectories);
                        if (!(result.Length == 0 || string.IsNullOrWhiteSpace(result[0])))
                        {
                            string plan = result[0];
                            string output = Functions.cmdExecute("cmd.exe", $"/c powercfg -import \"{plan}\"");
                            Functions.newLine(outputText, output);
                            string guid = output.Split("GUID: ").Last();
                            output = Functions.cmdExecute("cmd.exe", $"/c powercfg -setactive {guid}");
                            Functions.newLine(outputText, output);
                            output = Functions.cmdExecute("cmd.exe", "/c powercfg -getactivescheme");
                            Functions.newLine(outputText, output);
                            if (output.Contains(guid))
                            {
                                Functions.newLine(outputText, "Power plan installed successfully.");
                            }
                            else
                            {
                                Functions.newLine(outputText, "Power plan failed to install or is not active.", false, true);
                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        Functions.newLine(outputText, $"Error installing power plan: {ex}", true);
                    }
                }

                #endregion
                #region clear desktop

                if (settings[(int)Options.clearDesktop] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Clearing the desktop...");
                    string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    string[] desktop = Directory.GetFiles(path);
                    foreach (string file in desktop)
                    {
                        string ext = Path.GetExtension(file);
                        if (ext == string.Empty)
                        {
                            File.Delete(file);
                        }
                        else
                        {
                            Directory.Delete(file, true);
                        }
                    }
                    desktop = Directory.GetFiles(path);
                    if (null == desktop)
                    {
                        Functions.newLine(outputText, "Desktop cleared.");
                    }
                    else
                    {
                        Functions.newLine(outputText, "Some items not cleared from desktop.", false, true);
                    }
                }

                #endregion
                #region autostart zenon

                if (settings[(int)Options.autostartZenon] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Setting Optimate to automatically start...");
                    string dstPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup);
                    string name = "Optimate";
                    Functions.createShortcut(zenonHome, dstPath, zenonName, name);
                    string[] startup = Directory.GetFiles(dstPath);
                    bool exists = false;
                    foreach (string item in startup)
                    {
                        if (item.Contains(name))
                        {
                            exists = true;
                        }
                    }
                    if (exists)
                    {
                        Functions.newLine(outputText, $"Shortcut for {name} created in common startup.");
                    }
                    else
                    {
                        Functions.newLine(outputText, $"Shortcut for {name} was not created.", false, true);
                    }
                }

                #endregion
                #region create shortcuts

                if (settings[(int)Options.shortcuts] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Creating application shortcuts...");
                    string[] items = Directory.GetFiles(home, "syspin.exe", SearchOption.AllDirectories);
                    try{
                        if (items != null && !(string.IsNullOrWhiteSpace(items[0])))
                        {
                            string app = items[0];
                            string pin = "5386";
                            string[] applications = [
                                "\"C:\\Windows\\explorer.exe\"",
                                "\"C:\\Windows\\System32\\Taskmgr.exe\"",
                                "\"C:\\Windows System32\\cmd.exe\"",
                                $"\"{zenonHome}\\{zenonName}\""
                            ];

                            string unpin = "5387";
                            string appdata = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                            string quicklaunch = Path.Combine(appdata, @"Microsoft\Internet Explorer\Quick Launch");
                            string[] goodFiles = ["show desktop", "switch between windows", "desktop.ini"];
                            string[] taskbar = Directory.GetFiles(quicklaunch, "*.lnk", SearchOption.AllDirectories);

                            foreach (string item in taskbar)
                            {
                                if (!goodFiles.Contains(item))
                                {
                                    string tmp = item.Split('\\').Last();
                                    tmp = $"{item} {unpin}";
                                    Functions.cmdExecute(app, tmp);
                                }
                            }

                            foreach (string item in applications)
                            {
                                string tmp = string.Concat(item, " ", pin);
                                Functions.cmdExecute(app, tmp);
                            }

                            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                            Functions.createShortcut(zenonHome, desktop, zenonName, "Optimate");

                            Functions.newLine(outputText, $"Shortcuts created on taskbar and desktop.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while creating shortcuts: {ex}.", false, true);
                    }
                }
                
                #endregion
                #region registry lockdown

                if (settings[(int)Options.regLockdown] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Locking down system via windows registry...");

                    string psi = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";
                    Functions.cmdExecute(psi, "Get-AppxPackage *WebExperience* | Remove-AppxPackage");  // remove widgets

                    RegistryKey hkcu = Registry.CurrentUser;
                    RegistryKey hklm = Registry.LocalMachine;

                    string[] registries = [
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", // 0
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Search",    // 1
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager",    // 2
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced",     // 3
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\PushNotifications",     // 4
                        @"OFTWARE\Microsoft\PolicyManager\default\LockDown\AllowEdgeSwipe", // hklm
                        @"SOFTWARE\Policies\Microsoft\Windows\Explorer",    // 6
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Authentication\LogonUI",    // 7
                        @"Control Panel\Desktop",   // 8
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\AutoRotation"   // hklm // tablet
                    ];

                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[0], "NoWinKeys", 1, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[0], "NoDriveTypeAutoRun", 255, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[1], "SearchboxTaskbarMode", 1, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[2], "RotatingLockScreenOverlayEnabled", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[2], "RotatingLockScreenEnabled", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "Hidden", 1, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "HideFileExt", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "ShowCortanaButton", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "DontPrettyPath", 1, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[4], "ToastEnabled", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hklm, registries[5], "value", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[6], "DisableNotificationCenter", 1, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[7], "ShowTabletKeyboard", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[8], "TouchGestureSetting", 0, true, RegistryValueKind.DWord, true));
                    
                    if (deviceType == (int)Devices.tablet)
                    {
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[9], "Enable", 0, true, RegistryValueKind.DWord, true));
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "TaskbarAl", 0, true, RegistryValueKind.DWord, true));
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "TaskbarMn", 0, true, RegistryValueKind.DWord, true));
                    }
                }

                #endregion
                #region registry customizations

                if (settings[(int)Options.regCustom] == true)
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Customizing system via windows registry...");

                    RegistryKey hkcu = Registry.CurrentUser;
                    RegistryKey hklm = Registry.LocalMachine;

                    string[] registries = [
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Accent",
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion\PersonalizationCSP",
                        @"Control Panel\Desktop"
                    ];

                    string image = "";
                    string destination = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                    if (deviceType == (int)Devices.hmi)
                    {
                        string[] source = Directory.GetFiles(home, "logo_hmi.png", SearchOption.AllDirectories);
                        if (source != null && !(string.IsNullOrWhiteSpace(source[0]))) { image = source[0]; }
                    } 
                    else if (deviceType == (int)Devices.tablet)
                    {
                        string[] source = Directory.GetFiles(home, "logo_hmi.png", SearchOption.AllDirectories);
                        if (source != null && !(string.IsNullOrWhiteSpace(source[0]))) { image = source[0]; }
                    }
                    if (!string.IsNullOrWhiteSpace(image))
                    {
                        destination = Path.Combine(destination, image.Split("\\").Last());
                        File.Copy(image, destination, true);
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hklm, registries[2], "LockScreenImagePath", destination, true, RegistryValueKind.String, true));
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "wallpaper", destination, true, RegistryValueKind.String, true));
                    }

                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[0], "AppsUseLightTheme", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[0], "SystemUsesLightTheme", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[1], "AccentColor", 0xFF000000, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[1], "AccentColorMenu", 0xFF000000, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[1], "StartColorMenu", 0xFF000000, true, RegistryValueKind.DWord, true));
                }

                #endregion

                #endregion

                #region set identity

                #region computer name

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region set static ip

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region set locale & region

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region set timezone

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion
                #region set geoid

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "");

                #endregion

                #endregion

                #region cleanup

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "Cleaning up installation files...");

                #endregion
            });

            // Functions.psCommand($"Set-Timezone -Id \"{timezone}\"");
            // also disable sticky keys, filter keys, etc.
            // disable write caching
        }
    }
}

