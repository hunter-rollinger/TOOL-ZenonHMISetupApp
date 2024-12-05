using System.Diagnostics;
using System.IO.Compression;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using NetFwTypeLib;

namespace OptimateConfigurationApp
{
    public enum Devices { invalid, hmi, tablet, other };
    public enum Identification { customer, serialNumber, deviceIP, locale, timezone, geoID };
    public enum Options { fonts, firewall, powerPlan, clearDesktop, autostartZenon, shortcuts, regLockdown, regCustom, writeCache};
    public enum Applications { zenon, zenonUpdate, adobe, vnc, windirstat, aipscan, wireshark };

    partial class SetupProgressForm
    {
        static readonly string[] installerText = [
            "Installing Zenon Service Engine...",
            "Applying Zenon Build Update...",
            "Installing Adobe Reader X...",
            "Installing & Configuring VNC Viewer...",
            "Installing WinDirStat...",
            "Installing Angry IP Scanner...",
            "Installing Wireshark..."
            ];
        
        public int deviceType;
        public string? deviceIP;
        public string? subnetMask;
        public string? serialNumber;
        public string? locale;
        public string? timezone;
        public int? geoID;
        public bool testRun;
        public int totalTrue;
        public string zenonConfig;

        static readonly string home = Directory.GetCurrentDirectory();
        static readonly string zenonHome = @"C:\Program Files\COPA-DATA\zenon Software Platform 12\Engineering";
        static readonly string zenonName = "Zenrt32.exe";

        static readonly string psPath = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";

        #region timezone setup

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetTimeZoneInformation([In] ref TIME_ZONE_INFORMATION lpTimeZoneInformation);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct TIME_ZONE_INFORMATION
        {
            public int Bias;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string StandardName;
            public SYSTEMTIME StandardDate;
            public int StandardBias;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DaylightName;
            public SYSTEMTIME DaylightDate;
            public int DaylightBias;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct SYSTEMTIME
        {
            public ushort Year;
            public ushort Month;
            public ushort DayOfWeek;
            public ushort Day;
            public ushort Hour;
            public ushort Minute;
            public ushort Second;
            public ushort Milliseconds;
        }

        #endregion

        public Task autoConfig(bool[] install, bool[] settings, bool[] identity)
        {
            return Task.Run(() =>
            {
                // identity pt1
                #region set region

                Functions.replaceText(stageText, "Configuring device region information...");

                if (identity[(int)Identification.locale] && !string.IsNullOrWhiteSpace(locale))
                {
                    Functions.progress(progressBar);
                    try
                    {
                        Functions.cmdExecute(psPath, $"Set-WinUILanguageOverride -Language {locale}");
                        Functions.cmdExecute(psPath, $"Set-WinUserLanguageList -LanguageList {locale} -Force");
                        Functions.cmdExecute(psPath, $"Set-Culture {locale}");
                        Functions.newLine(outputText, $"Locale set to {locale}.");
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while setting locale: {ex}", true);
                    }
                }

                if (identity[(int)Identification.timezone] && !string.IsNullOrWhiteSpace(timezone))
                {
                    Functions.progress(progressBar);
                    try
                    {
                        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(timezone);
                        TIME_ZONE_INFORMATION tzInfo = new()
                        {
                            Bias = (int)tzi.BaseUtcOffset.TotalMinutes,
                            StandardName = tzi.StandardName,
                            StandardDate = new SYSTEMTIME(),
                            StandardBias = 0,
                            DaylightName = tzi.DaylightName,
                            DaylightDate = new SYSTEMTIME(),
                            DaylightBias = -60
                        };
                        bool result = SetTimeZoneInformation(ref tzInfo);
                        if (result)
                        {
                            Functions.newLine(outputText, $"Timezone changed to {timezone}");
                        }
                        else
                        {
                            Functions.newLine(outputText, "Unknown error while setting timezone. Configure manually.", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while setting timezone: {ex}", true);
                    }
                }

                if (identity[(int)Identification.geoID])
                {
                    Functions.progress(progressBar);
                    try
                    {
                        string output = Functions.cmdExecute(psPath, $"Set-WinHomeLocation -GeoId {geoID}");
                        Functions.newLine(outputText, $"GeoID set to {geoID}");
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while setting GeoID: {ex}", true);
                    }
                }

                #endregion

                // install
                #region install applications

                string[] files = Directory.GetFiles(home, "ZenonSetup.config", SearchOption.AllDirectories);
                if (files != null && files.Length > 0 && !string.IsNullOrWhiteSpace(files[0]))
                {
                    zenonConfig = files[0];
                }
                else
                {
                    install[0] = false;
                    install[1] = false;
                    zenonConfig = "INVALID";
                    Functions.newLine(outputText, "Zenon Config not found. Place the config file in the program directory and retry.", true);
                }

                string zenonArgs = $"/silent CDP_WORKLOADCONFIG_PATH=\"{zenonConfig}\" CDP_WORKLOAD=\"JonesSetup\"";
                string[][] programs = [
                    [zenonName, "softwareplatform.exe", zenonHome, zenonArgs],
                    ["", "buildupdate.exe", zenonHome, "/silent"],
                    ["AcroRd32.exe", "adobe1001.msi", @"C:\Program Files (x86)\Adobe\Reader 10.0\Reader", "/quiet"],
                    ["vncviewer.exe", "uvnc1381.msi", @"C:\Program Files\uvnc bvba\UltraVnc", "SERVERVIEWER=1 SERVICE=1 PASSWORD=\"tinman\" /quiet"],
                    ["windirstat.exe", "windirstat112.exe", @"C:\Program Files (x86)\WinDirStat", "/S"],
                    ["ipscan.exe", "aipscan391.exe", @"C:\Program Files\Angry IP Scanner", "/S"],
                    ["Wireshark.exe", "wireshark426.exe", @"C:\Program Files\Wireshark", "/S"]
                ];

                for (int i = 0; i < programs.Length; i++)
                {
                    if (install[i])
                    {
                        Functions.progress(progressBar);
                        string[] app = programs[i];
                        Functions.replaceText(stageText, installerText[i]);
                        Functions.newLine(outputText, installerText[i]);
                        string output = Functions.installMsi(app[0], app[1], app[2], app[3]);
                        Functions.newLine(outputText, output);
                    }
                }

                #endregion

                // settings
                #region fonts

                if (settings[(int)Options.fonts])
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
                            ProcessStartInfo exe = new ProcessStartInfo
                            {
                                FileName = searchResults[0],
                                WorkingDirectory = searchResults[0].Replace(appName, ""),
                                Arguments = "/copy",
                                UseShellExecute = false,
                                CreateNoWindow = true
                            };
                            using Process process = Process.Start(exe)!;
                            if (!process.WaitForExit(10000)) { process.Kill(); }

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

                if (settings[(int)Options.firewall])
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Configuring firewall rules...");
                    try
                    {
                        Type netFwPolicy2Type = Type.GetTypeFromProgID("HNetCfg.FwPolicy2")!;
                        INetFwPolicy2 firewall = (INetFwPolicy2)Activator.CreateInstance(netFwPolicy2Type)!;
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
                
                if (settings[(int)Options.powerPlan])
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Setting up power plan...");
                    try
                    {
                        string[] result = Directory.GetFiles(home, "*.pow", SearchOption.AllDirectories);
                        if (!(result.Length == 0 || string.IsNullOrWhiteSpace(result[0])))
                        {
                            string plan = result[0];
                            string name = Path.GetFileNameWithoutExtension(plan);

                            string list = Functions.cmdExecute("cmd.exe", "/c powercfg /list");
                            if (!list.Contains(name))
                            {
                                string output = Functions.cmdExecute("cmd.exe", $"/c powercfg -import \"{plan}\"");
                                string guid = output.Split("GUID: ").Last();
                                Functions.cmdExecute("cmd.exe", $"/c powercfg -setactive {guid}");
                                output = Functions.cmdExecute("cmd.exe", "/c powercfg -getactivescheme");
                                Functions.newLine(outputText, $"Active {output}");
                                if (output.Contains(guid))
                                {
                                    Functions.newLine(outputText, "Power plan installed successfully.");
                                }
                                else
                                {
                                    Functions.newLine(outputText, "Power plan failed to install or is not active.", false, true);
                                }
                            }
                            else
                            {
                                Functions.newLine(outputText, "Power plan already installed.");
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

                if (settings[(int)Options.clearDesktop])
                {
                    try
                    {
                        Functions.progress(progressBar);
                        Functions.replaceText(stageText, "Clearing the desktop...");
                        string[] paths = [
                            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory)
                            ];

                        foreach (string path in paths)
                        {
                            string[] desktop = Directory.GetFiles(path);
                            foreach (string file in desktop)
                            {
                                if (!file.Contains("desktop.ini"))
                                {
                                    string ext = Path.GetExtension(file);
                                    if (ext == string.Empty)
                                    {
                                        Directory.Delete(file, true);
                                    }
                                    else
                                    {
                                        File.Delete(file);
                                    }
                                }
                            }
                            desktop = Directory.GetFiles(path);
                            if (desktop.Length < 3)
                            {
                                Functions.newLine(outputText, "Desktop cleared.");
                            }
                            else
                            {
                                Functions.newLine(outputText, "Some items not cleared from desktop.", false, true);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while clearing desktop: {ex}.", true);
                    }
                }

                #endregion
                #region autostart zenon

                if (settings[(int)Options.autostartZenon])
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

                if (settings[(int)Options.shortcuts])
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

                if (settings[(int)Options.regLockdown] && ((deviceType == (int)Devices.hmi) || (deviceType == (int)Devices.tablet)))
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Locking down system via windows registry...");
                    Functions.newLine(outputText, "Beginning registry lockdown...");

                    string psi = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";
                    Functions.cmdExecute(psi, "Get-AppxPackage *WebExperience* | Remove-AppxPackage");  // remove widgets

                    RegistryKey hkcu = Registry.CurrentUser;
                    RegistryKey hklm = Registry.LocalMachine;

                    string currentVersion = @"SOFTWARE\Microsoft\Windows\CurrentVersion\";

                    string[] registries = [
                        @$"{currentVersion}Policies\Explorer", // 0
                        @$"{currentVersion}Search",    // 1
                        @$"{currentVersion}ContentDeliveryManager",    // 2
                        @$"{currentVersion}Explorer\Advanced",     // 3
                        @$"{currentVersion}PushNotifications",     // 4
                        @"SOFTWARE\Microsoft\PolicyManager\default\LockDown\AllowEdgeSwipe",    // hklm
                        @"SOFTWARE\Policies\Microsoft\Windows\Explorer",    // 6
                        @$"{currentVersion}Authentication\LogonUI",    // 7
                        @"Control Panel\Desktop",   // 8
                        @$"{currentVersion}AutoRotation",   // hklm
                        @"Control Panel\Accessibility\",    // 10
                        @"Control Panel\Accessibility\Keyboard Response"    // 11
                    ];

                    try
                    {
                        Functions.RegEdit.modifyItem(hkcu, registries[0], "NoWinKeys", 1, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[0], "NoDriveTypeAutoRun", 255, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[1], "SearchboxTaskbarMode", 1, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[2], "RotatingLockScreenOverlayEnabled", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[2], "RotatingLockScreenEnabled", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[3], "Hidden", 1, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[3], "HideFileExt", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[3], "ShowCortanaButton", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[3], "DontPrettyPath", 1, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[3], "TaskbarAl", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[3], "TaskbarMn", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[4], "ToastEnabled", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[4], "LockScreenToastEnabled", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hklm, registries[5], "value", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[6], "DisableNotificationCenter", 1, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[7], "ShowTabletKeyboard", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[8], "TouchGestureSetting", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[8], "ScreenSaveActive", "0", true, RegistryValueKind.String, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[9], "Enable", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "StickyKeys"), "Flags", "506", true, RegistryValueKind.String, true);
                        Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "ToggleKeys"), "Flags", "58", true, RegistryValueKind.String, true);
                        Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "MouseKeys"), "Flags", "0", true, RegistryValueKind.String, true);
                        Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "HighContrast"), "Flags", "0", true, RegistryValueKind.String, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[11], "Flags", "122", true, RegistryValueKind.String, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[11], "BounceTime", "0", true, RegistryValueKind.String, true);

                        Functions.newLine(outputText, "Registry lockdown complete.");
                    }
                    catch(Exception ex)
                    {
                        Functions.newLine(outputText, $"Error while configuring registry lockdown: {ex}", false, true);
                    }
                }

                #endregion
                #region registry customizations

                if (settings[(int)Options.regCustom] && ((deviceType == (int)Devices.hmi) || (deviceType == (int)Devices.tablet)))
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Customizing system via windows registry...");
                    Functions.newLine(outputText, "Beginning registry customization...");

                    RegistryKey hkcu = Registry.CurrentUser;
                    RegistryKey hklm = Registry.LocalMachine;

                    string currentVersion = @"SOFTWARE\Microsoft\Windows\CurrentVersion\";

                    string[] registries = [
                        @$"{currentVersion}Themes\Personalize",
                        @$"{currentVersion}Explorer\Accent",
                        @$"{currentVersion}PersonalizationCSP",
                        @"Control Panel\Desktop"
                    ];

                    string image = "";
                    string destination = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                    try
                    {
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
                            Functions.RegEdit.modifyItem(hklm, registries[2], "LockScreenImagePath", destination, true, RegistryValueKind.String, true);
                            Functions.RegEdit.modifyItem(hkcu, registries[3], "wallpaper", destination, true, RegistryValueKind.String, true);
                        }

                        Functions.RegEdit.modifyItem(hkcu, registries[0], "AppsUseLightTheme", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[0], "SystemUsesLightTheme", 0, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[1], "AccentColor", 0xFF000000, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[1], "AccentColorMenu", 0xFF000000, true, RegistryValueKind.DWord, true);
                        Functions.RegEdit.modifyItem(hkcu, registries[1], "StartColorMenu", 0xFF000000, true, RegistryValueKind.DWord, true);

                        Functions.newLine(outputText, "Registry customization complete.");
                    }
                    catch(Exception ex)
                    {
                        Functions.newLine(outputText, $"Error configuring registry customizations: {ex}", true);
                    }
                }

                #endregion
                #region disable write caching

                if (settings[(int)Options.writeCache])
                {
                    Functions.replaceText(stageText, "Disabling Write Caching...");
                    Functions.progress(progressBar);

                    string mainPath = @"SYSTEM\CurrentControlSet\Enum";
                    string[] regPaths = [
                        @$"{mainPath}\SCSI",
                        @$"{mainPath}\IDE",
                        @$"{mainPath}\USBSTOR",
                        @$"{mainPath}\PCI",
                        @$"{mainPath}\SATA"
                    ];

                    try
                    {
                        foreach (string regPath in regPaths)
                        {
                            using RegistryKey key = Registry.LocalMachine.OpenSubKey(regPath)!;
                            if (key != null)
                            {
                                foreach (string diskKey in key.GetSubKeyNames())
                                {
                                    using RegistryKey deviceKey = key.OpenSubKey(diskKey)!;
                                    if (deviceKey != null)
                                    {
                                        foreach (string deviceSubkey in deviceKey.GetSubKeyNames())
                                        {
                                            string path = $@"{regPath}\{diskKey}\{deviceSubkey}\Device Parameters\Disk";
                                            RegistryKey hklm = Registry.LocalMachine;
                                            Functions.RegEdit.modifyItem(Registry.LocalMachine, path, "UserWriteCacheSetting", 0, true, RegistryValueKind.DWord, true);
                                        }
                                        Functions.newLine(outputText, "Write caching disabled.");
                                    }
                                    else
                                    {
                                        Functions.newLine(outputText, "Error while disabling write cache.", false, true);
                                    }
                                }
                            }
                            else
                            {
                                Functions.newLine(outputText, "Error while disabling write cache.", false, true);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error while disabling write cache on a drive: {ex}");
                    }
                }

                #endregion

                // identity pt2
                #region computer name
                
                if (identity[(int)Identification.serialNumber] && ((deviceType == (int)Devices.hmi) || (deviceType == (int)Devices.tablet)))
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Setting device name and description...");
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(serialNumber))
                        {
                            string oldName = "";
                            string newName = "";
                            string oldDesc = "";

                            serialNumber = serialNumber.ToUpperInvariant();
                            if (serialNumber.First() != 'S') { serialNumber = string.Concat('S', serialNumber); }

                            if (deviceType == (int)Devices.tablet) { newName = $"{serialNumber}-TABLET"; }
                            else if (deviceType == (int)Devices.hmi) { newName = $"{serialNumber}-HMI"; }
                            
                            oldName = Functions.cmdExecute(psPath, "(Get-WmiObject -Class Win32_ComputerSystem).Name");
                            oldDesc = Functions.cmdExecute(psPath, "(Get-WmiObject -Class Win32_ComputerSystem).Description");
                            string newDesc = $"{oldName}  {oldDesc}";

                            string newCMP = newName.Trim().ToUpperInvariant();
                            string oldCMP = oldName.Trim().ToUpperInvariant();

                            if (string.Compare(newCMP, oldCMP) != 0)
                            {
                                Functions.cmdExecute(psPath, $"Rename-Computer -NewName {newName} -Force");
                                Functions.cmdExecute(psPath, $"net config server /srvcomment:\"{newDesc}\"");
                                Functions.newLine(outputText, $"Old Computer Name: {oldName}");
                                Functions.newLine(outputText, $"New Computer Name: {newName}");
                                Functions.newLine(outputText, $"Old Computer Description: {oldDesc}");
                                Functions.newLine(outputText, $"New Computer Description: {newDesc}");
                            }
                            else
                            {
                                Functions.newLine(outputText, $"Computer name already set.");
                            }
                        }
                        else
                        {
                            Functions.newLine(outputText, $"Computer name empty. Skipping...");
                        }
                    }
                    catch(Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while setting device name: {ex}", true);
                    }
                }

                #endregion
                #region set static ip

                if (identity[(int)Identification.deviceIP] && ((deviceType == (int)Devices.hmi) || (deviceType == (int)Devices.tablet)))
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Setting static IP address...");
                    try
                    {
                        NetworkInterface active = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault
                            (ni => ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet && ni.OperationalStatus == OperationalStatus.Up);
                        if (active != null)
                        {
                            string adapter = active.Name;
                            string netsh = $"interface ip set address \"{adapter}\" static {deviceIP} {subnetMask}";
                            string output = Functions.cmdExecute("netsh", netsh);
                            Functions.newLine(outputText, $"{adapter} configured with static IP {deviceIP}");
                        }
                        else
                        {
                            Functions.newLine(outputText, "Unknown error retrieving network adapters. Ensure one is connected.", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while setting static IP address: {ex}", true);
                    }
                }

                #endregion

                #region cleanup & exit

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "Cleaning up installation files...");
                try
                {
                    string[] allowedFiles = [
                        "adobe1001.msi", "data1.cab", "jones.pow", "logo_hmi.png", "logo_tablet.png",
                        "syspin.exe", "uvnc1381.msi", "windirstat112.exe", "wireshark426.exe",
                        "zenonsetup.config", "aipscan391.exe", "fonts.zip", "fonts"
                        ];
                    string[] fileList = Directory.GetFiles(home);
                    foreach (string file in fileList)
                    {
                        string tmp = file.Split('\\').Last();
                        if (allowedFiles.Contains(tmp.ToLowerInvariant()))
                        {
                            string ext = Path.GetExtension(file);
                            if (ext == string.Empty)
                            {
                                Directory.Delete(file, true);
                            }
                            else
                            {
                                File.Delete(file);
                            }
                        }
                    }
                    Functions.newLine(outputText, "Installation files cleared.");
                }
                catch(Exception ex)
                {
                    Functions.newLine(outputText, $"Error encountered during cleanup: {ex}", false, true);
                }

                Functions.progress(progressBar);
                Functions.replaceText(stageText, "Installation & Configuration Complete.");
                Functions.newLine(outputText, "Installation & Configuration Complete.");
                Functions.newLine(outputText, "");
                Invoke(new Action(() => TopMost = false));
                Invoke(new Action(() => SendToBack()));
                var exitResult = MessageBox.Show("Installation & Configuration complete.\nExit application & Reboot?", _run.titleBarText, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (exitResult == DialogResult.Yes)
                {
                    reboot = true;
                    completed = true;
                    Close();
                }
                else
                {
                    reboot = false;
                    completed = true;
                }

                #endregion
            });
        }
    }
}