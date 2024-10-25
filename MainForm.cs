namespace OptimateConfigurationApp
{
    public partial class MainForm : Form
    {
        public int installSelection;
        public MainForm(Run run)
        {
            InitializeComponent();
            _run = run;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            Text = _run.titleBarText;
        }
        private void MainForm_Closed(object sender, EventArgs e)
        {
            Functions.exitApp(false, 0);
        }
        private void selectionChanged(object sender, EventArgs e)
        {
            SetupProgressForm config = new SetupProgressForm(_run);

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
                        SetupForm setupForm = new SetupForm(_run);
                        SetupProgressForm config = new SetupProgressForm(_run);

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

                        bool[] progs = [];
                        bool[] settings = [];

                        if (installSelection == 1)
                        {
                            for (int i = 0; i < progs.Length-2; i++) { progs[i] = true; }
                            for (int i = 0; i < settings.Length; i++) { settings[i] = true; }
                            config.autoConfig(progs, settings);
                        }
                        else if (installSelection == 2)
                        {
                            for (int i = 0; i < progs.Length; i++) { progs[i] = true; }
                            for (int i = 0; i < settings.Length; i++) { settings[i] = true; }
                            config.autoConfig(progs, settings);
                        }
                        else if (installSelection == 3)
                        {
                            setupForm.Show();
                        }

                        config.deviceIP = ipAddress.Text;
                        config.serialNumber = serialNumber.Text;
                    }
                    break;
                default:
                    break;
            }
        }
    }
}
