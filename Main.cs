namespace OptimateConfigurationApp
{
    public class Run
    {
        public string titleBarText = "Optimate Configuration Tool";
        public bool[] identity = new bool[6];
        public bool[] settings = new bool[9];
        public bool[] progs = new bool[7];      // zenon & update are 0 & 1 (scroll to line 104 & 105)
        [MTAThread]
        internal static void Main()
        {
            ApplicationConfiguration.Initialize();
            string currentPath = Directory.GetCurrentDirectory();
            string filePath = Path.Combine(currentPath, "optimateInstaller.cfg");
            Run run = new();
            if (OperatingSystem.IsWindows())
            {
                DriveInfo drive = new(Path.GetPathRoot(currentPath)!);
                if (drive.DriveType == DriveType.Fixed)
                {
                    if (!currentPath.Contains("desktop", StringComparison.CurrentCultureIgnoreCase))
                    {
                        Functions.ExtractFiles();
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
                                        int tmpI;
                                        int section;
                                        config.deviceType = int.Parse(device);

                                        // IDENTIFICATION
                                        section = Array.FindIndex(cfgFile, z => z.Contains("identification")) + 1;

                                        tmpI = (int)Identification.customer;
                                        string customerName = cfgFile[section + tmpI].Split('=').Last() ?? string.Empty;
                                        if (!string.IsNullOrWhiteSpace(customerName))
                                        {
                                            run.titleBarText = string.Concat(run.titleBarText, " : ", customerName);
                                            run.identity[tmpI] = true;
                                        }

                                        tmpI = (int)Identification.serialNumber;
                                        config.serialNumber = cfgFile[section + tmpI].Split('=').Last() ?? string.Empty;
                                        if (string.IsNullOrWhiteSpace(config.serialNumber)) { run.identity[tmpI] = false; } else { run.identity[tmpI] = true; }

                                        tmpI = (int)Identification.deviceIP;
                                        config.deviceIP = cfgFile[section + tmpI].Split('=').Last() ?? string.Empty;
                                        config.subnetMask = cfgFile[section + tmpI + 1].Split('=').Last() ?? string.Empty;
                                        if (string.IsNullOrWhiteSpace(config.deviceIP) && string.IsNullOrWhiteSpace(config.subnetMask)) { run.identity[tmpI] = false; } else { run.identity[tmpI] = true; }

                                        tmpI = (int)Identification.locale;
                                        config.locale = cfgFile[section + tmpI + 1].Split('=').Last() ?? string.Empty;
                                        if (string.IsNullOrWhiteSpace(config.locale)) { run.identity[tmpI] = false; } else { run.identity[tmpI] = true; }

                                        tmpI = (int)Identification.timezone;
                                        config.timezone = cfgFile[section + tmpI + 1].Split('=').Last() ?? string.Empty;
                                        if (string.IsNullOrWhiteSpace(config.timezone)) { run.identity[tmpI] = false; } else { run.identity[tmpI] = true; }

                                        tmpI = (int)Identification.geoID;
                                        try { config.geoID = int.Parse(cfgFile[section + tmpI + 1].Split('=').Last()); } catch { config.geoID = 0; }
                                        if (config.geoID == 0) { run.identity[tmpI] = false; } else { run.identity[tmpI] = true; }

                                        foreach (bool item in run.identity) { if (item) { config.totalTrue++; } }

                                        // OPTIONS
                                        section = Array.FindIndex(cfgFile, z => z.Contains("options"));
                                        for (int x = 1; x < 10; x++)
                                        {
                                            tmpS = cfgFile[section + x].Split('=').Last() ?? bool.FalseString;
                                            try { tmpB = bool.Parse(tmpS); } catch { tmpB = false; }
                                            run.settings[x-1] = tmpB;
                                            if (tmpB) { config.totalTrue++; }
                                        }

                                        // APPLICATIONS
                                        section = Array.FindIndex(cfgFile, z => z.Contains("applications"));

                                        tmpS = cfgFile[section + 1].Split('=').Last() ?? bool.FalseString;
                                        try { tmpB = bool.Parse(tmpS); } catch { tmpB = false; }
                                        run.progs[0] = tmpB;
                                        run.progs[1] = tmpB;
                                        if (tmpB) { config.totalTrue += 2; }

                                        for (int x = 2; x < 7; x++)
                                        {
                                            tmpS = cfgFile[section + x].Split('=').Last() ?? bool.FalseString;
                                            try { tmpB = bool.Parse(tmpS); } catch { tmpB = false; }
                                            run.progs[x] = tmpB;
                                            if (tmpB) { config.totalTrue++; }
                                        }

                                        // DEBUG
                                        try { config.testRun = bool.Parse(cfgFile[Array.FindIndex(cfgFile, z => z.Contains("configfiledebugging")) + 1].Split('=').Last()); } catch { config.testRun = false; }

                                        config.progressBar.Maximum = config.totalTrue + 1;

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
            }
            else
            {   // operating system is not windows
                MessageBox.Show("Unsupported Operating System.", run.titleBarText, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Functions.exitApp(false, 10);
            }
        }
    }
}