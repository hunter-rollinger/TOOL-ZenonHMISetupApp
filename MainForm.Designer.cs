namespace OptimateConfigurationApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label label1;
            Label label2;
            Label serialNum;
            Label label4;
            standard = new RadioButton();
            advanced = new RadioButton();
            custom = new RadioButton();
            continueButton = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            hmi = new RadioButton();
            tablet = new RadioButton();
            other = new RadioButton();
            serialNumber = new TextBox();
            ipAddress = new TextBox();
            setIP = new CheckBox();
            checkBox2 = new CheckBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            serialNum = new Label();
            label4 = new Label();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            tableLayoutPanel1.SetColumnSpan(label1, 4);
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.WindowText;
            label1.Location = new Point(3, 7);
            label1.Name = "label1";
            label1.Size = new Size(384, 15);
            label1.TabIndex = 1;
            label1.Text = "Please select the setup method for the Optimate Configuration Tool";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            tableLayoutPanel1.SetColumnSpan(label2, 4);
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.WindowText;
            label2.Location = new Point(3, 67);
            label2.Name = "label2";
            label2.Size = new Size(234, 15);
            label2.TabIndex = 5;
            label2.Text = "What type of device is being configured?";
            // 
            // serialNum
            // 
            serialNum.Anchor = AnchorStyles.Left;
            serialNum.AutoSize = true;
            serialNum.BackColor = Color.Transparent;
            tableLayoutPanel1.SetColumnSpan(serialNum, 4);
            serialNum.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            serialNum.ForeColor = SystemColors.WindowText;
            serialNum.Location = new Point(3, 127);
            serialNum.Name = "serialNum";
            serialNum.Size = new Size(255, 15);
            serialNum.TabIndex = 6;
            serialNum.Text = "What is the machine / project serial number?";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            tableLayoutPanel1.SetColumnSpan(label4, 4);
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.WindowText;
            label4.Location = new Point(3, 187);
            label4.Name = "label4";
            label4.Size = new Size(218, 15);
            label4.TabIndex = 11;
            label4.Text = "What is the desired device IP address?";
            // 
            // standard
            // 
            standard.Anchor = AnchorStyles.Left;
            standard.AutoSize = true;
            standard.BackColor = Color.Transparent;
            standard.Cursor = Cursors.Hand;
            standard.ForeColor = SystemColors.WindowText;
            standard.Location = new Point(3, 5);
            standard.Name = "standard";
            standard.Size = new Size(72, 19);
            standard.TabIndex = 0;
            standard.Text = "Standard";
            standard.UseVisualStyleBackColor = false;
            standard.CheckedChanged += selectionChanged;
            // 
            // advanced
            // 
            advanced.Anchor = AnchorStyles.Left;
            advanced.AutoSize = true;
            advanced.BackColor = Color.Transparent;
            advanced.Cursor = Cursors.Hand;
            advanced.ForeColor = SystemColors.WindowText;
            advanced.Location = new Point(102, 5);
            advanced.Name = "advanced";
            advanced.Size = new Size(78, 19);
            advanced.TabIndex = 2;
            advanced.Text = "Advanced";
            advanced.UseVisualStyleBackColor = false;
            advanced.CheckedChanged += selectionChanged;
            // 
            // custom
            // 
            custom.Anchor = AnchorStyles.Left;
            custom.AutoSize = true;
            custom.BackColor = Color.Transparent;
            custom.Cursor = Cursors.Hand;
            custom.ForeColor = SystemColors.WindowText;
            custom.Location = new Point(202, 5);
            custom.Name = "custom";
            custom.Size = new Size(67, 19);
            custom.TabIndex = 3;
            custom.Text = "Custom";
            custom.UseVisualStyleBackColor = false;
            custom.CheckedChanged += selectionChanged;
            // 
            // continueButton
            // 
            continueButton.Anchor = AnchorStyles.Left;
            continueButton.Enabled = false;
            continueButton.Location = new Point(303, 213);
            continueButton.Name = "continueButton";
            continueButton.Size = new Size(94, 24);
            continueButton.TabIndex = 4;
            continueButton.Text = "Continue";
            continueButton.UseVisualStyleBackColor = true;
            continueButton.Click += continueButton_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 3);
            tableLayoutPanel1.Controls.Add(serialNumber, 0, 5);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 2);
            tableLayoutPanel1.Controls.Add(serialNum, 0, 4);
            tableLayoutPanel1.Controls.Add(label4, 0, 6);
            tableLayoutPanel1.Controls.Add(ipAddress, 0, 7);
            tableLayoutPanel1.Controls.Add(setIP, 1, 7);
            tableLayoutPanel1.Controls.Add(checkBox2, 1, 5);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 1);
            tableLayoutPanel1.Controls.Add(continueButton, 3, 7);
            tableLayoutPanel1.Location = new Point(12, 15);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 9;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.Size = new Size(400, 240);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel2, 3);
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel2.Controls.Add(hmi, 0, 0);
            tableLayoutPanel2.Controls.Add(tablet, 1, 0);
            tableLayoutPanel2.Controls.Add(other, 2, 0);
            tableLayoutPanel2.Location = new Point(0, 90);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(300, 30);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // hmi
            // 
            hmi.Anchor = AnchorStyles.Left;
            hmi.AutoSize = true;
            hmi.BackColor = Color.Transparent;
            hmi.Cursor = Cursors.Hand;
            hmi.ForeColor = SystemColors.WindowText;
            hmi.Location = new Point(3, 5);
            hmi.Name = "hmi";
            hmi.Size = new Size(48, 19);
            hmi.TabIndex = 7;
            hmi.Text = "HMI";
            hmi.UseVisualStyleBackColor = false;
            // 
            // tablet
            // 
            tablet.Anchor = AnchorStyles.Left;
            tablet.AutoSize = true;
            tablet.BackColor = Color.Transparent;
            tablet.Cursor = Cursors.Hand;
            tablet.ForeColor = SystemColors.WindowText;
            tablet.Location = new Point(102, 5);
            tablet.Name = "tablet";
            tablet.Size = new Size(56, 19);
            tablet.TabIndex = 8;
            tablet.Text = "Tablet";
            tablet.UseVisualStyleBackColor = false;
            // 
            // other
            // 
            other.Anchor = AnchorStyles.Left;
            other.AutoSize = true;
            other.BackColor = Color.Transparent;
            other.Cursor = Cursors.Hand;
            other.ForeColor = SystemColors.WindowText;
            other.Location = new Point(202, 5);
            other.Name = "other";
            other.Size = new Size(55, 19);
            other.TabIndex = 10;
            other.Text = "Other";
            other.UseVisualStyleBackColor = false;
            // 
            // serialNumber
            // 
            serialNumber.Anchor = AnchorStyles.Left;
            serialNumber.Location = new Point(3, 153);
            serialNumber.MaxLength = 5;
            serialNumber.Name = "serialNumber";
            serialNumber.PlaceholderText = "17693";
            serialNumber.Size = new Size(94, 23);
            serialNumber.TabIndex = 13;
            // 
            // ipAddress
            // 
            ipAddress.Anchor = AnchorStyles.Left;
            ipAddress.Location = new Point(3, 213);
            ipAddress.MaxLength = 15;
            ipAddress.Name = "ipAddress";
            ipAddress.PlaceholderText = "192.168.1.241";
            ipAddress.Size = new Size(94, 23);
            ipAddress.TabIndex = 12;
            // 
            // setIP
            // 
            setIP.Anchor = AnchorStyles.Left;
            setIP.AutoSize = true;
            setIP.Checked = true;
            setIP.CheckState = CheckState.Checked;
            tableLayoutPanel1.SetColumnSpan(setIP, 2);
            setIP.Location = new Point(103, 215);
            setIP.Name = "setIP";
            setIP.Size = new Size(130, 19);
            setIP.TabIndex = 14;
            setIP.Text = "Set Device Static IP?";
            setIP.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.Anchor = AnchorStyles.Left;
            checkBox2.AutoSize = true;
            checkBox2.Checked = true;
            checkBox2.CheckState = CheckState.Checked;
            tableLayoutPanel1.SetColumnSpan(checkBox2, 2);
            checkBox2.Location = new Point(103, 155);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(112, 19);
            checkBox2.TabIndex = 15;
            checkBox2.Text = "Rename Device?";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel3, 3);
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tableLayoutPanel3.Controls.Add(standard, 0, 0);
            tableLayoutPanel3.Controls.Add(advanced, 1, 0);
            tableLayoutPanel3.Controls.Add(custom, 2, 0);
            tableLayoutPanel3.Location = new Point(0, 30);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(300, 30);
            tableLayoutPanel3.TabIndex = 11;
            // 
            // MainForm
            // 
            AcceptButton = continueButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(424, 267);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Undefined";
            TopMost = true;
            FormClosed += MainForm_Closed;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Run _run;
        private Label label1;
        private RadioButton standard;
        private RadioButton advanced;
        private RadioButton custom;
        private Button continueButton;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel1;
        private RadioButton hmi;
        private RadioButton tablet;
        private RadioButton other;
        private TextBox serialNumber;
        private TextBox ipAddress;
        private CheckBox setIP;
        private CheckBox checkBox2;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
    }
}
