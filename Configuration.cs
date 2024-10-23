using System.Diagnostics;

namespace OptimateConfigurationApp
{
    public enum Devices { hmi, tablet, other };
    public enum PID // list of programs so they can be referenced easier
    {
        powerPlan, shortcuts, clearDesktop, deviceID, language,
        staticIP, firewall, zenFonts, regeditLockdown, regeditCustom,
        adobeInstall, vncInstall, windirInstall, scannerInstall, sharkInstall
    };  // why does this exist?

    partial class SetupProgressForm
    {
        public int deviceType;
        public string? deviceIP;
        public string? serialNumber;
        public bool testRun;
        public string? locale;
        public string? timezone;
        public int? geoID;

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

        public void autoConfig(bool[] install, bool[] settings)
        {
            MessageBox.Show("step 1");
            #region fonts

            string appName = "fontreg.exe";
            string[] searchResults = Directory.GetFiles(home, appName, SearchOption.AllDirectories);
            if (string.IsNullOrEmpty(searchResults[0]) == false)
            {
                string fontRegPath = searchResults[0];
                var fontInstall = new ProcessStartInfo()
                {
                    FileName = appName,
                    Arguments = "/copy",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using Process process = Process.Start(fontInstall)!;
                process.WaitForExit();

                string[] fontList = Directory.GetFiles(home, "*.ttf", SearchOption.AllDirectories);
                bool[] results = new bool[fontList.Length];
                int i = -1;

                foreach (string font in fontList)
                {
                    i++;
                    using (Font fontTest = new Font(
                        font,
                        12,
                        FontStyle.Regular,
                        GraphicsUnit.Pixel))
                    {
                        if (fontTest.Name == font)
                        {
                            results[i] = true;
                        }
                        else
                        {
                            results[i] = false;
                        }
                    };
                }
            }
            else
            {
                var result = MessageBox.Show("Error retrieving fonts. Continue?", "Error", MessageBoxButtons.OKCancel);
                if (result == DialogResult.Cancel)
                {
                    Environment.Exit(0);
                }
            }
            
            #endregion
            MessageBox.Show("step 2");
            #region firewall
            #endregion
            MessageBox.Show("step 3");
            #region power plan
            #endregion
            MessageBox.Show("step 4");
            #region install apps
            #endregion
            MessageBox.Show("step 5");
            #region clear desktop
            #endregion
            MessageBox.Show("step 6");
            #region shortcuts

            #endregion
            MessageBox.Show("step 7");
            #region identity
            #endregion
            MessageBox.Show("step 8");
            #region static ip
            #endregion
            MessageBox.Show("step 9");
            #region locale
            #endregion
            MessageBox.Show("step 10");
            #region registry lockdown
            #endregion
            MessageBox.Show("step 11");
            #region registry customizations
            #endregion
            MessageBox.Show("end");
            
            //Functions.psCommand($"Set-Timezone -Id \"{timezone}\"");
        }
    }
}

