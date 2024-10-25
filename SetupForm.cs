namespace OptimateConfigurationApp
{
    public partial class SetupForm : Form
    {
        
        public SetupForm(Run run)
        {
            InitializeComponent();
            _run = run;
        }
        public void SetupForm_Load()
        {
            updateAll_CheckBox(true);
            Text = _run.titleBarText;
        }
        public void SetupForm_Closed(object sender, EventArgs e)
        {
            Functions.exitApp(false, 0);
        }
        private void continueButton_Click(object sender, EventArgs e)
        {
             bool[] settings = [
                powerPlan.Checked,
                shortcuts.Checked,
                clearDesktop.Checked,
                deviceID.Checked,
                language.Checked,
                staticIP.Checked,
                firewall.Checked,
                zenFonts.Checked,
                regeditLockdown.Checked,
                regeditCustom.Checked
            ];
            bool[] install = [
                adobeInstall.Checked,
                vncInstall.Checked,
                windirInstall.Checked,
                scannerInstall.Checked,
                sharkInstall.Checked
            ];

            Hide();
            SetupProgressForm config = new SetupProgressForm(_run);
            config.autoConfig(install, settings);
        }
        private void selectAll_Click(object sender, EventArgs e)
        {
            updateAll_CheckBox(true);
        }
        private void selectNone_Click(object sender, EventArgs e)
        {
            updateAll_CheckBox(false);
        }
        internal void updateAll_CheckBox(bool state)
        {
            powerPlan.Checked = state;
            shortcuts.Checked = state;
            clearDesktop.Checked = state;
            deviceID.Checked = state;
            language.Checked = state;
            staticIP.Checked = state;
            firewall.Checked = state;
            zenFonts.Checked = state;
            regeditLockdown.Checked = state;
            regeditCustom.Checked = state;
            adobeInstall.Checked = state;
            vncInstall.Checked = state;
            windirInstall.Checked = state;
            scannerInstall.Checked = state;
            sharkInstall.Checked = state;
        }
    }
}
