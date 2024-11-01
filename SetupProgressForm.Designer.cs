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
            expand = new Button();
            outputText = new RichTextBox();
            stageText = new RichTextBox();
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
            outputlog.Location = new Point(12, 85);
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
            progressBar.Step = 1;
            progressBar.TabIndex = 0;
            // 
            // expand
            // 
            expand.Location = new Point(276, 74);
            expand.Name = "expand";
            expand.Size = new Size(120, 23);
            expand.TabIndex = 5;
            expand.Text = "Show Less Details";
            expand.UseVisualStyleBackColor = true;
            expand.Click += expand_Click;
            // 
            // outputText
            // 
            outputText.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            outputText.Location = new Point(12, 103);
            outputText.MinimumSize = new Size(384, 150);
            outputText.Name = "outputText";
            outputText.ReadOnly = true;
            outputText.ScrollBars = RichTextBoxScrollBars.ForcedBoth;
            outputText.Size = new Size(384, 150);
            outputText.TabIndex = 1;
            outputText.TabStop = false;
            outputText.Text = "";
            // 
            // stageText
            // 
            stageText.BorderStyle = BorderStyle.None;
            stageText.Location = new Point(12, 53);
            stageText.MaximumSize = new Size(384, 0);
            stageText.Multiline = false;
            stageText.Name = "stageText";
            stageText.ReadOnly = true;
            stageText.ScrollBars = RichTextBoxScrollBars.None;
            stageText.ShortcutsEnabled = false;
            stageText.Size = new Size(384, 15);
            stageText.TabIndex = 7;
            stageText.TabStop = false;
            stageText.Text = "";
            // 
            // SetupProgressForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(408, 265);
            Controls.Add(stageText);
            Controls.Add(expand);
            Controls.Add(outputlog);
            Controls.Add(progresslabel);
            Controls.Add(progressBar);
            Controls.Add(outputText);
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
        private Label progresslabel;
        private Button expand;
        private Label outputlog;
        public RichTextBox outputText;
        public RichTextBox stageText;
    }
}