namespace OptimateConfigurationApp
{
    public partial class MainForm : Form
    {
        public bool[] install = [false, false, false, false, false, false, false];
        public bool[] settings = [false, false, false, false, false, false, false, false, false];
        public bool[] identity = [false, false, false, false, false, false];
        public int installSelection;
        public MainForm(Run run, MainForm main = null!)
        {
            InitializeComponent();
            _run = run;
            _main = main;
            Text = _run.titleBarText;
        }
        private void MainForm_Closed(object sender, EventArgs e)
        {
            Functions.exitApp(false, 0);
        }
        private void selectionChanged(object sender, EventArgs e)
        {
            if (standard.Checked)
            {
                installSelection = 1;
            }
            else if (advanced.Checked)
            {
                installSelection = 2;
            }
            else if (custom.Checked)
            {
                installSelection = 3;
            }
            else
            {
                installSelection = 0;
            }
            if (installSelection != 0)
            {
                continueButton.Enabled = true;
            }
            else
            {
                continueButton.Enabled = false;
            }
        }
        private void continueButton_Click(object sender, EventArgs e)
        {
            string selection = "";
            switch (installSelection)
            {
                case 1:
                    selection = "Standard";
                    goto case 9;
                case 2:
                    selection = "Advanced";
                    goto case 9;
                case 3:
                    selection = "Custom";
                    goto case 9;
                case 9:
                    DialogResult result = MessageBox.Show($"Continue with {selection} installation?", "Confirm Selection", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        Hide();
                        SetupForm setupForm = new(_run, _main);
                        SetupProgressForm config = new(_run);

                        if (hmi.Checked)
                        {
                            config.deviceType = (int)Devices.hmi;
                        }
                        else if (tablet.Checked)
                        {
                            config.deviceType = (int)Devices.tablet;
                        }
                        else if (other.Checked)
                        {
                            config.deviceType = (int)Devices.other;
                        }

                        if (installSelection == 1)
                        {
                            // zenon, zenon update, adobe, vnc, windirstat, ip scan, wireshark
                            install = [true, true, true, true, false, false, false];
                            // fonts, ports, power plan, desktop, autostart, shortcuts, reg lockdown, reg custom, write caching
                            settings = [true, true, false, false, true, true, true, false, true];
                        }
                        else if (installSelection == 2)
                        {
                            // zenon, zenon update, adobe, vnc, windirstat, ip scan, wireshark
                            install = [true, true, true, true, true, true, true];
                            // fonts, ports, power plan, desktop, autostart, shortcuts, reg lockdown, reg custom, write caching
                            settings = [true, true, true, true, true, true, true, true, true];
                        }


                        if (renameDevice.Checked)
                        {
                            config.serialNumber = serialNumber.Text;
                            identity[1] = true;
                        }
                        
                        if (setIP.Checked)
                        {
                            config.deviceIP = ipAddress.Text;
                            config.subnetMask = subnetAddress.Text;
                            identity[2] = true;
                        }
                        
                        if (setLocale.Checked)
                        { 
                            config.locale = locale.Text;
                            identity[3] = true;
                        }
                        
                        if (setTimezone.Checked)
                        {
                            config.timezone = timezone.Text;
                            identity[4] = true;
                        }

                        if (setGeoID.Checked)
                        {
                            try
                            {
                                config.geoID = int.Parse(geoID.Text);
                                identity[5] = true;
                            }
                            catch
                            {
                                config.geoID = 0;
                                identity[5] = false;
                            }
                        }

                        if (installSelection != 3)
                        {
                            config.autoConfig(install, settings, identity);
                        }
                        else
                        {
                            setupForm.Show();
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Functions.exitApp(false, 0);
        }
    }
}
