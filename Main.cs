namespace OptimateConfigurationApp
{
    public class Run
    {
        public string titleBarText = "Optimate Configuration Tool";
        public bool[] progs = new bool[5];
        public bool[] settings = new bool[10];
        [STAThread]
        internal static void Main()
        {
            ApplicationConfiguration.Initialize();
            string currentPath = Directory.GetCurrentDirectory();
            string filePath = Path.Combine(currentPath, "optimateInstaller.cfg");
            Run run = new();
            if (OperatingSystem.IsWindows())
            {
                Functions.ExtractFiles();
                if (!currentPath.Contains("desktop", StringComparison.CurrentCultureIgnoreCase))
                {
                    if (File.Exists(filePath))
                    {
                        string[] cfgFile = [];
                        try { cfgFile = File.ReadAllLines(filePath); } catch { }
                        if (cfgFile.Length > 1)
                        {
                            for (int i = 0; i < cfgFile.Length; i++)
                            {
                                try { cfgFile[i] = cfgFile[i][..cfgFile[i].IndexOf(';')]; } catch { }
                                cfgFile[i] = cfgFile[i].Trim();
                                if (cfgFile[i].Contains("timezone") || cfgFile[i].Contains("customer")) { continue; }
                                cfgFile[i] = cfgFile[i].Replace(" ", "");
                                cfgFile[i] = cfgFile[i].ToLowerInvariant();
                            }

                            string customerName = cfgFile[2].Split('=').Last() ?? string.Empty;
                            if (!string.IsNullOrEmpty(customerName))
                            {
                                run.titleBarText = string.Concat(run.titleBarText, ":", customerName);
                            }

                            if (cfgFile[1].Contains("autorun=true"))
                            {
                                SetupProgressForm config = new(run);
                                string device = cfgFile[3].Split('=').Last();
                                if (device == "1" || device == "2" || device == "3")
                                {
                                    config.deviceType = int.Parse(device);
                                    config.deviceIP = cfgFile[5].Split('=').Last() ?? string.Empty;
                                    config.serialNumber = cfgFile[6].Split('=').Last() ?? string.Empty;
                                    config.locale = cfgFile[7].Split('=').Last() ?? string.Empty;
                                    config.timezone = cfgFile[8].Split('=').Last() ?? string.Empty;
                                    try { config.geoID = int.Parse(cfgFile[9].Split('=').Last()); } catch { config.geoID = 0; }
                                    try { config.testRun = bool.Parse(cfgFile[37].Split('=').Last()); } catch { config.testRun = false; }

                                    int installType = int.Parse(cfgFile[4][12..]);
                                    switch (installType)
                                    {
                                        case 1: // progs 0-2
                                            for (int i = 0; i < run.progs.Length - 2; i++) { run.progs[i] = true; }
                                            for (int i = 0; i < run.settings.Length; i++) { run.settings[i] = true; }
                                            Application.Run(config);    // needs to be modified to match program list in configuration
                                            break;
                                        case 2:
                                            for (int i = 0; i < run.progs.Length; i++) { run.progs[i] = true; }
                                            for (int i = 0; i < run.settings.Length; i++) { run.settings[i] = true; }
                                            Application.Run(config);    // needs to be modified to match program list in configuration
                                            break;
                                        case 3:
                                            try
                                            {
                                                for (int i = 20; i < 25; i++)
                                                {
                                                    int index = int.Parse(cfgFile[i].Substring(11, 1));
                                                    run.progs[index] = bool.Parse(cfgFile[i].Split('=').Last());
                                                }
                                                for (int i = 26; i < 35; i++)
                                                {
                                                    int index = int.Parse(cfgFile[i].Substring(15, 1));
                                                    run.settings[index] = bool.Parse(cfgFile[i].Split('=').Last());
                                                }
                                                Application.Run(config);
                                            }
                                            catch
                                            {
                                                goto default;
                                            }
                                            break;
                                        default:
                                            MessageBox.Show("Invalid configuration file.", run.titleBarText, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            Functions.exitApp(false, 11);
                                            break;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Invalid Device Type in Configuration File.", run.titleBarText, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    Functions.exitApp(false, 11);
                                }
                            }
                            else
                            {   // config file exists but autorun is set to false
                                var response = MessageBox.Show("Configuration file is present but autorun is set to false. Load program?", run.titleBarText, MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
                                if (response == DialogResult.Yes)
                                {
                                    Application.Run(new MainForm(run));
                                }
                                else
                                {
                                    Functions.exitApp(false);
                                }
                            }
                        }
                        else
                        {   // cfg file is empty or could not be read
                            var response = MessageBox.Show("Configuration file is empty or could not be read. Load program?", run.titleBarText, MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
                            if (response == DialogResult.Yes)
                            {
                                Application.Run(new MainForm(run));
                            }
                            else
                            {
                                Functions.exitApp(false);
                            }
                            
                        }
                    }
                    else
                    {   // config file does not exist
                        Application.Run(new MainForm(run));
                    }
                }
                else
                {   // program was placed on desktop
                    MessageBox.Show("The desktop is not a valid location for this application. Please move it somewhere else.", run.titleBarText, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Functions.exitApp(false, 16);
                }
            }
            else
            {   // operating system is not windows
                MessageBox.Show("Unsupported Operating System.", run.titleBarText, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Functions.exitApp(false, 10);
            }
        }
    }
}