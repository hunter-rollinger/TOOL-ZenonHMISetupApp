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
        #region variable declaration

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

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool setTimeZone([In] ref TIME_ZONE_INFORMATION lpTimeZoneInformation);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool setGeoID(int GeoId);
        [DllImport("msvcrt.dll", SetLastError = true, CharSet = CharSet.Ansi)]
        static extern IntPtr setlocale(int category, string locale);
        const int LC_ALL = 0;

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
                        IntPtr result = setlocale(LC_ALL, locale);

                        if (result != IntPtr.Zero)
                        {
                            Functions.newLine(outputText, $"Locale set to {locale}.");
                        }
                        else
                        {
                            Functions.newLine(outputText, "Unknown error while setting locale. Configure manually.", true);
                        }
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
                        bool result = setTimeZone(ref tzInfo);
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
                        if (geoID != null) { setGeoID((int)geoID!); }
                        Functions.newLine(outputText, $"Set device GeoID to {geoID}");
                    }
                    catch (Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while setting GeoID: {ex}", true);
                    }
                }

                #endregion

                // install apps
                #region install applications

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

                // configuration options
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
                        if (!file.Contains("desktop.ini"))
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

                if ((settings[(int)Options.regLockdown] == true) && (deviceType != (int)Devices.other))
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Locking down system via windows registry...");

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
                        @$"{currentVersion}AutoRotation",   // hklm // tablet
                        @"Control Panel\Accessibility\",    // 10
                        @"Control Panel\Accessibility\Keyboard Response"    // 11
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
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[4], "LockScreenToastEnabled", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hklm, registries[5], "value", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[6], "DisableNotificationCenter", 1, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[7], "ShowTabletKeyboard", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[8], "TouchGestureSetting", 0, true, RegistryValueKind.DWord, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[8], "ScreenSaveActive", "0", true, RegistryValueKind.String, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "StickyKeys"), "Flags", "506", true, RegistryValueKind.String, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "ToggleKeys"), "Flags", "58", true, RegistryValueKind.String, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "MouseKeys"), "Flags", "0", true, RegistryValueKind.String, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, Path.Combine(registries[10], "HighContrast"), "Flags", "0", true, RegistryValueKind.String, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[11], "Flags", "122", true, RegistryValueKind.String, true));
                    Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[11], "BounceTime", "0", true, RegistryValueKind.String, true));

                    if (deviceType == (int)Devices.tablet)
                    {
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[9], "Enable", 0, true, RegistryValueKind.DWord, true));
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "TaskbarAl", 0, true, RegistryValueKind.DWord, true));
                        Functions.newLine(outputText, Functions.RegEdit.modifyItem(hkcu, registries[3], "TaskbarMn", 0, true, RegistryValueKind.DWord, true));
                    }
                }

                #endregion
                #region registry customizations

                if ((settings[(int)Options.regCustom] == true) && (deviceType != (int)Devices.other))
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Customizing system via windows registry...");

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
                            using RegistryKey scsiKey = Registry.LocalMachine.OpenSubKey(regPath)!;
                            if (scsiKey != null)
                            {
                                foreach (string diskKey in scsiKey.GetSubKeyNames())
                                {
                                    using RegistryKey deviceKey = scsiKey.OpenSubKey(diskKey)!;
                                    if (deviceKey != null)
                                    {
                                        foreach (string deviceSubkey in deviceKey.GetSubKeyNames())
                                        {
                                            string path = $@"{regPath}\{diskKey}\{deviceSubkey}\Device Parameters\Disk";
                                            RegistryKey hklm = Registry.LocalMachine;
                                            string output = Functions.RegEdit.modifyItem(Registry.LocalMachine, path, "UserWriteCacheSetting", 0, true, RegistryValueKind.DWord, true);
                                            Functions.newLine(outputText, output);
                                        }
                                    }
                                }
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
                
                if (identity[(int)Identification.serialNumber])
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Setting device name and description...");
                    try
                    {
                        if (deviceType != (int)Devices.other)
                        {
                            string psPath = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";
                            string oldName = "";
                            string newName = "";
                            string oldDesc = "";
                            if (deviceType == (int)Devices.tablet) { newName = $"{serialNumber}-TABLET"; }
                            else if (deviceType == (int)Devices.hmi) { newName = $"{serialNumber}-HMI"; }

                            oldName = Functions.cmdExecute(psPath, "(Get-WmiObject -Class Win32_ComputerSystem).Name");
                            oldDesc = Functions.cmdExecute(psPath, "(Get-WmiObject -Class Win32_ComputerSystem).Description");
                            string newDesc = $"{oldName} | {oldDesc}";

                            Functions.cmdExecute(psPath, $"Rename-Computer -NewName {newName} -Force");
                            Functions.cmdExecute(psPath, $"net config server /srvcomment:{newDesc}");
                            Functions.newLine(outputText, $"Old Computer Name: {oldName}");
                            Functions.newLine(outputText, $"New Computer Name: {newName}");
                            Functions.newLine(outputText, $"Old Computer Description: {oldDesc}");
                            Functions.newLine(outputText, $"New Computer Description: {newDesc}");
                        }
                    }
                    catch(Exception ex)
                    {
                        Functions.newLine(outputText, $"Error encountered while setting device name: {ex}", true);
                    }
                }
                
                #endregion
                #region set static ip
                
                if (identity[(int)Identification.deviceIP])
                {
                    Functions.progress(progressBar);
                    Functions.replaceText(stageText, "Setting static IP address...");
                    try
                    {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.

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

#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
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
                        "ZenonSetup.config", "aipscan391.exe", "fonts" // zip file and extracted folder
                        ];
                    string[] fileList = Directory.GetFiles(home);
                    foreach (string file in fileList)
                    {
                        string tmp = file.Split('\\').Last();
                        if (allowedFiles.Contains(file.ToLowerInvariant()))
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
                    }
                }
                catch(Exception ex)
                {
                    Functions.newLine(outputText, $"Error encountered during cleanup: {ex}", false, true);
                }

                Functions.replaceText(stageText, "Installation & Configuration Complete.");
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

