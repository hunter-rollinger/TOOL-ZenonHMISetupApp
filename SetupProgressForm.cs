using Windows.Media.Protection;

namespace OptimateConfigurationApp
{
    public partial class SetupProgressForm : Form
    {
        private bool expanded = true;
        private bool completed = false;
        private bool reboot = false;

        public SetupProgressForm(Run run)
        {
            InitializeComponent();
            _run = run;
            Text = _run.titleBarText;
        }

        private void SetupProgressForm_Load(object sender, EventArgs e)
        {
            expand_Click(sender, e);
            if (testRun == true)
            {
                MessageBox.Show("Configuration file is valid. Test run success.", _run.titleBarText, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                Functions.exitApp(false, 0);
            }
        }

        private void SetupProgressForm_Closing(object sender, FormClosingEventArgs e)
        {
            if (completed)
            {
                if (reboot)
                {
                    Functions.exitApp(true, 0);
                }
                else
                {
                    Functions.exitApp(false, 0);
                }
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void expand_Click(object sender, EventArgs e)
        {
            if (expanded == false)
            {
                expanded = true;
                expand.Text = "Show Less Detail";
                Height = 304;
            }
            else
            {
                expanded = false;
                expand.Text = "Show More Detail";
                Height = 148;
            }
            outputlog.Visible = expanded;
            outputText.Visible = expanded;
        }

        private void SetupProgressForm_Shown(object sender, EventArgs e)
        {
            installationProcess();
        }

        private async void installationProcess()
        {
            await autoConfig(_run.progs, _run.settings, _run.identity);
        }
    }
}
