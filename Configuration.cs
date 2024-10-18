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
            MessageBox.Show("complete");
            #region fonts
            #endregion
            #region firewall
            #endregion
            #region power plan
            #endregion
            #region install apps
            #endregion
            #region clear desktop
            #endregion
            #region shortcuts
            
            #endregion
            #region identity
            #endregion
            #region static ip
            #endregion
            #region locale
            #endregion
            #region registry lockdown
            #endregion
            #region registry customizations
            #endregion

            //Functions.psCommand($"Set-Timezone -Id \"{timezone}\"");
        }
    }
}

