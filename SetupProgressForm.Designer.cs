namespace OptimateConfigurationApp
{
    partial class SetupProgressForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label progresslabel;
            outputlog = new Label();
            progressBar = new ProgressBar();
            outputText = new TextBox();
            expand = new Button();
            progresslabel = new Label();
            SuspendLayout();
            // 
            // progresslabel
            // 
            progresslabel.AutoSize = true;
            progresslabel.Location = new Point(12, 9);
            progresslabel.Name = "progresslabel";
            progresslabel.Size = new Size(132, 15);
            progresslabel.TabIndex = 3;
            progresslabel.Text = "Configuration Progress:";
            // 
            // outputlog
            // 
            outputlog.AutoSize = true;
            outputlog.Location = new Point(12, 67);
            outputlog.Name = "outputlog";
            outputlog.Size = new Size(71, 15);
            outputlog.TabIndex = 4;
            outputlog.Text = "Output Log:";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 27);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(384, 23);
            progressBar.TabIndex = 0;
            // 
            // outputText
            // 
            outputText.Location = new Point(12, 85);
            outputText.Multiline = true;
            outputText.Name = "outputText";
            outputText.Size = new Size(384, 150);
            outputText.TabIndex = 1;
            // 
            // expand
            // 
            expand.Location = new Point(276, 56);
            expand.Name = "expand";
            expand.Size = new Size(120, 23);
            expand.TabIndex = 5;
            expand.Text = "Show Less Details";
            expand.UseVisualStyleBackColor = true;
            expand.Click += expand_Click;
            // 
            // SetupProgressForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(408, 247);
            Controls.Add(expand);
            Controls.Add(outputlog);
            Controls.Add(progresslabel);
            Controls.Add(outputText);
            Controls.Add(progressBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SetupProgressForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Undefined";
            TopMost = true;
            FormClosing += SetupProgressForm_Closing;
            Load += SetupProgressForm_Load;
            Shown += SetupProgressForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Run _run;
        public ProgressBar progressBar;
        public TextBox outputText;
        private Label progresslabel;
        private Button expand;
        private Label outputlog;
    }
}