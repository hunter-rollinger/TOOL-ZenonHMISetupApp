namespace OptimateConfigurationApp
{
    public class Run
    {
        public string titleBarText = "Optimate Configuration Tool";
        public bool[] identity = new bool[6];
        public bool[] settings = new bool[8];
        public bool[] progs = new bool[6];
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
                                if (cfgFile[i].Contains("timezone") || cfgFile[i].Contains("customer")) 
                                {
                                    cfgFile[i] = cfgFile[i].Replace(" = ", "=");
                                    cfgFile[i] = cfgFile[i].Replace("{", "");
                                    cfgFile[i] = cfgFile[i].Replace("}", "");
                                    continue; 
                                }
                                cfgFile[i] = cfgFile[i].Replace(" ", "");
                                cfgFile[i] = cfgFile[i].ToLowerInvariant();
                            }


                            if (cfgFile[1].Contains("autorun=true"))
                            {
                                SetupProgressForm config = new(run);
                                string device = cfgFile[2].Split('=').Last();
                                if (device == "1" || device == "2" || device == "3")
                                {
                                    string tmpS;
                                    bool tmpB;
                                    int section;
                                    config.deviceType = int.Parse(device);

                                    // IDENTIFICATION
                                    section = Array.FindIndex(cfgFile, z => z.Contains("identification"));

                                    string customerName = cfgFile[section + 1].Split('=').Last() ?? string.Empty;
                                    if (!string.IsNullOrEmpty(customerName)) { run.titleBarText = string.Concat(run.titleBarText, " : ", customerName); }

                                    config.serialNumber = cfgFile[section + 2].Split('=').Last() ?? string.Empty;
                                    if (string.IsNullOrEmpty(config.serialNumber)) { run.identity[1] = false; } else { run.identity[1] = true; }

                                    config.deviceIP = cfgFile[section + 3].Split('=').Last() ?? string.Empty;
                                    if (string.IsNullOrEmpty(config.deviceIP)) { run.identity[2] = false; } else { run.identity[2] = true; }

                                    config.locale = cfgFile[section + 4].Split('=').Last() ?? string.Empty;
                                    if (string.IsNullOrEmpty(config.locale)) { run.identity[3] = false; } else { run.identity[3] = true; }

                                    config.timezone = cfgFile[section + 5].Split('=').Last() ?? string.Empty;
                                    if (string.IsNullOrEmpty(config.timezone)) { run.identity[4] = false; } else { run.identity[4] = true; }

                                    try { config.geoID = int.Parse(cfgFile[section + 6].Split('=').Last()); } catch { config.geoID = 0; }
                                    if (config.geoID == 0) { run.identity[5] = false; } else { run.identity[5] = true; }

                                    // OPTIONS
                                    section = Array.FindIndex(cfgFile, z => z.Contains("options"));
                                    for (int x = 1; x < 9; x++)
                                    {
                                        tmpS = cfgFile[section + x].Split('=').Last() ?? bool.FalseString;
                                        try { tmpB = bool.Parse(tmpS); } catch { tmpB = false; }
                                        run.settings[x-1] = tmpB;
                                    }

                                    // APPLICATIONS
                                    section = Array.FindIndex(cfgFile, z => z.Contains("applications"));
                                    for (int x = 1; x < 7; x++)
                                    {
                                        tmpS = cfgFile[25 + x].Split('=').Last() ?? bool.FalseString;
                                        try { tmpB = bool.Parse(tmpS); } catch { tmpB = false; }
                                        run.settings[x-1] = tmpB;
                                    }

                                    // DEBUG
                                    try { config.testRun = bool.Parse(cfgFile[Array.FindIndex(cfgFile, z => z.Contains("testRun"))].Split('=').Last()); } catch { config.testRun = false; }   // GET AND SET TEST RUN

                                    Application.Run(config);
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