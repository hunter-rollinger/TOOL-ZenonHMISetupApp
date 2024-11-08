namespace OptimateConfigurationApp
{
    public partial class SetupForm : Form
    {

        public SetupForm(Run run, MainForm main)
        {
            InitializeComponent();
            _run = run;
            _main = main;
            Text = _run.titleBarText;
        }
        public void SetupForm_Load()
        {
            updateAll_CheckBox(true);
        }
        public void SetupForm_Closed(object sender, EventArgs e)
        {
            Functions.exitApp(false, 0);
        }
        private void continueButton_Click(object sender, EventArgs e)
        {
            bool[] settings = [
                zenonInstall.Checked,
                powerPlan.Checked,
                shortcuts.Checked,
                clearDesktop.Checked,
                firewall.Checked,
                zenFonts.Checked,
                regeditLockdown.Checked,
                regeditCustom.Checked,
                writeCache.Checked
            ];
            bool[] install = [
                zenonInstall.Checked,
                adobeInstall.Checked,
                vncInstall.Checked,
                windirInstall.Checked,
                scannerInstall.Checked,
                sharkInstall.Checked
            ];

            Hide();
            SetupProgressForm config = new SetupProgressForm(_run);
            config.autoConfig(install, settings, _main.identity);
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
            firewall.Checked = state;
            zenFonts.Checked = state;
            regeditLockdown.Checked = state;
            regeditCustom.Checked = state;
            adobeInstall.Checked = state;
            vncInstall.Checked = state;
            windirInstall.Checked = state;
            scannerInstall.Checked = state;
            sharkInstall.Checked = state;
            zenonInstall.Checked = state;
            autoZenon.Checked = state;
            writeCache.Checked = state;
        }
    }
}
