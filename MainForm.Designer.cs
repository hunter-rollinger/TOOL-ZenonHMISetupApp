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
            Label label3;
            Label label5;
            Label label6;
            Label label7;
            standard = new RadioButton();
            advanced = new RadioButton();
            custom = new RadioButton();
            continueButton = new Button();
            hmi = new RadioButton();
            tablet = new RadioButton();
            other = new RadioButton();
            ipAddress = new TextBox();
            setIP = new CheckBox();
            serialNumber = new TextBox();
            renameDevice = new CheckBox();
            timezone = new TextBox();
            setTimezone = new CheckBox();
            locale = new TextBox();
            setLocale = new CheckBox();
            setGeoID = new CheckBox();
            geoID = new TextBox();
            exit = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            subnetAddress = new TextBox();
            label1 = new Label();
            label2 = new Label();
            serialNum = new Label();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.WindowText;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(289, 15);
            label1.TabIndex = 0;
            label1.Text = "Please select the setup method for the application.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.WindowText;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(234, 15);
            label2.TabIndex = 4;
            label2.Text = "What type of device is being configured?";
            // 
            // serialNum
            // 
            serialNum.AutoSize = true;
            serialNum.BackColor = Color.Transparent;
            serialNum.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            serialNum.ForeColor = SystemColors.WindowText;
            serialNum.Location = new Point(12, 106);
            serialNum.Name = "serialNum";
            serialNum.Size = new Size(114, 15);
            serialNum.TabIndex = 8;
            serialNum.Text = "RAJ Serial Number:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.WindowText;
            label4.Location = new Point(12, 136);
            label4.Name = "label4";
            label4.Size = new Size(68, 15);
            label4.TabIndex = 11;
            label4.Text = "IP Address:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.WindowText;
            label3.Location = new Point(12, 256);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 20;
            label3.Text = "Timezone:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.WindowText;
            label5.Location = new Point(12, 196);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 99;
            label5.Text = "Locale:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.WindowText;
            label6.Location = new Point(12, 226);
            label6.Name = "label6";
            label6.Size = new Size(46, 15);
            label6.TabIndex = 17;
            label6.Text = "GeoID:";
            // 
            // standard
            // 
            standard.AutoSize = true;
            standard.BackColor = Color.Transparent;
            standard.Cursor = Cursors.Hand;
            standard.ForeColor = SystemColors.WindowText;
            standard.Location = new Point(0, 18);
            standard.Name = "standard";
            standard.Size = new Size(72, 19);
            standard.TabIndex = 1;
            standard.TabStop = true;
            standard.Text = "Standard";
            standard.UseVisualStyleBackColor = false;
            standard.CheckedChanged += selectionChanged;
            // 
            // advanced
            // 
            advanced.AutoSize = true;
            advanced.BackColor = Color.Transparent;
            advanced.Cursor = Cursors.Hand;
            advanced.ForeColor = SystemColors.WindowText;
            advanced.Location = new Point(90, 18);
            advanced.Name = "advanced";
            advanced.Size = new Size(78, 19);
            advanced.TabIndex = 2;
            advanced.TabStop = true;
            advanced.Text = "Advanced";
            advanced.UseVisualStyleBackColor = false;
            advanced.CheckedChanged += selectionChanged;
            // 
            // custom
            // 
            custom.AutoSize = true;
            custom.BackColor = Color.Transparent;
            custom.Cursor = Cursors.Hand;
            custom.ForeColor = SystemColors.WindowText;
            custom.Location = new Point(180, 18);
            custom.Name = "custom";
            custom.Size = new Size(67, 19);
            custom.TabIndex = 3;
            custom.TabStop = true;
            custom.Text = "Custom";
            custom.UseVisualStyleBackColor = false;
            custom.CheckedChanged += selectionChanged;
            // 
            // continueButton
            // 
            continueButton.Enabled = false;
            continueButton.Location = new Point(245, 303);
            continueButton.Name = "continueButton";
            continueButton.Size = new Size(70, 24);
            continueButton.TabIndex = 24;
            continueButton.Text = "Continue";
            continueButton.UseVisualStyleBackColor = true;
            continueButton.Click += continueButton_Click;
            // 
            // hmi
            // 
            hmi.AutoSize = true;
            hmi.BackColor = Color.Transparent;
            hmi.Cursor = Cursors.Hand;
            hmi.ForeColor = SystemColors.WindowText;
            hmi.Location = new Point(0, 18);
            hmi.Name = "hmi";
            hmi.Size = new Size(48, 19);
            hmi.TabIndex = 5;
            hmi.TabStop = true;
            hmi.Text = "HMI";
            hmi.UseVisualStyleBackColor = false;
            // 
            // tablet
            // 
            tablet.AutoSize = true;
            tablet.BackColor = Color.Transparent;
            tablet.Cursor = Cursors.Hand;
            tablet.ForeColor = SystemColors.WindowText;
            tablet.Location = new Point(70, 18);
            tablet.Name = "tablet";
            tablet.Size = new Size(56, 19);
            tablet.TabIndex = 6;
            tablet.TabStop = true;
            tablet.Text = "Tablet";
            tablet.UseVisualStyleBackColor = false;
            // 
            // other
            // 
            other.AutoSize = true;
            other.BackColor = Color.Transparent;
            other.Cursor = Cursors.Hand;
            other.ForeColor = SystemColors.WindowText;
            other.Location = new Point(140, 18);
            other.Name = "other";
            other.Size = new Size(55, 19);
            other.TabIndex = 7;
            other.TabStop = true;
            other.Text = "Other";
            other.UseVisualStyleBackColor = false;
            // 
            // ipAddress
            // 
            ipAddress.Location = new Point(86, 132);
            ipAddress.MaxLength = 15;
            ipAddress.Name = "ipAddress";
            ipAddress.PlaceholderText = "192.168.1.241";
            ipAddress.Size = new Size(90, 23);
            ipAddress.TabIndex = 12;
            // 
            // setIP
            // 
            setIP.AutoSize = true;
            setIP.Checked = true;
            setIP.CheckState = CheckState.Checked;
            setIP.Location = new Point(182, 134);
            setIP.Name = "setIP";
            setIP.Size = new Size(92, 19);
            setIP.TabIndex = 13;
            setIP.Text = "Set Static IP?";
            setIP.UseVisualStyleBackColor = true;
            // 
            // serialNumber
            // 
            serialNumber.Location = new Point(132, 102);
            serialNumber.MaxLength = 5;
            serialNumber.Name = "serialNumber";
            serialNumber.PlaceholderText = "17693";
            serialNumber.Size = new Size(50, 23);
            serialNumber.TabIndex = 9;
            // 
            // renameDevice
            // 
            renameDevice.AutoSize = true;
            renameDevice.Checked = true;
            renameDevice.CheckState = CheckState.Checked;
            renameDevice.Location = new Point(188, 104);
            renameDevice.Name = "renameDevice";
            renameDevice.Size = new Size(112, 19);
            renameDevice.TabIndex = 10;
            renameDevice.Text = "Rename Device?";
            renameDevice.UseVisualStyleBackColor = true;
            // 
            // timezone
            // 
            timezone.Location = new Point(15, 274);
            timezone.MaxLength = 15;
            timezone.Name = "timezone";
            timezone.PlaceholderText = "Eastern Standard Time";
            timezone.Size = new Size(300, 23);
            timezone.TabIndex = 22;
            // 
            // setTimezone
            // 
            setTimezone.AutoSize = true;
            setTimezone.Checked = true;
            setTimezone.CheckState = CheckState.Checked;
            setTimezone.Location = new Point(81, 254);
            setTimezone.Name = "setTimezone";
            setTimezone.Size = new Size(101, 19);
            setTimezone.TabIndex = 21;
            setTimezone.Text = "Set Timezone?";
            setTimezone.UseVisualStyleBackColor = true;
            // 
            // locale
            // 
            locale.Location = new Point(63, 192);
            locale.MaxLength = 15;
            locale.Name = "locale";
            locale.PlaceholderText = "en-US";
            locale.Size = new Size(45, 23);
            locale.TabIndex = 15;
            // 
            // setLocale
            // 
            setLocale.AutoSize = true;
            setLocale.Checked = true;
            setLocale.CheckState = CheckState.Checked;
            setLocale.Location = new Point(114, 194);
            setLocale.Name = "setLocale";
            setLocale.Size = new Size(84, 19);
            setLocale.TabIndex = 16;
            setLocale.Text = "Set Locale?";
            setLocale.UseVisualStyleBackColor = true;
            // 
            // setGeoID
            // 
            setGeoID.AutoSize = true;
            setGeoID.Checked = true;
            setGeoID.CheckState = CheckState.Checked;
            setGeoID.Location = new Point(135, 224);
            setGeoID.Name = "setGeoID";
            setGeoID.Size = new Size(82, 19);
            setGeoID.TabIndex = 19;
            setGeoID.Text = "Set GeoID?";
            setGeoID.UseVisualStyleBackColor = true;
            // 
            // geoID
            // 
            geoID.Location = new Point(64, 222);
            geoID.MaxLength = 15;
            geoID.Name = "geoID";
            geoID.PlaceholderText = "244";
            geoID.Size = new Size(65, 23);
            geoID.TabIndex = 18;
            // 
            // exit
            // 
            exit.Location = new Point(15, 303);
            exit.Name = "exit";
            exit.Size = new Size(70, 24);
            exit.TabIndex = 23;
            exit.Text = "Exit";
            exit.UseVisualStyleBackColor = true;
            exit.Click += exit_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(standard);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(advanced);
            panel1.Controls.Add(custom);
            panel1.Location = new Point(12, 12);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(305, 40);
            panel1.TabIndex = 0;
            panel1.TabStop = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(other);
            panel2.Controls.Add(hmi);
            panel2.Controls.Add(tablet);
            panel2.Location = new Point(12, 55);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(305, 40);
            panel2.TabIndex = 4;
            panel2.TabStop = true;
            // 
            // subnetAddress
            // 
            subnetAddress.Location = new Point(116, 162);
            subnetAddress.MaxLength = 15;
            subnetAddress.Name = "subnetAddress";
            subnetAddress.PlaceholderText = "255.255.255.0";
            subnetAddress.Size = new Size(90, 23);
            subnetAddress.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.WindowText;
            label7.Location = new Point(12, 166);
            label7.Name = "label7";
            label7.Size = new Size(97, 15);
            label7.TabIndex = 25;
            label7.Text = "Subnet Address:";
            // 
            // MainForm
            // 
            AcceptButton = continueButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(329, 336);
            Controls.Add(subnetAddress);
            Controls.Add(label7);
            Controls.Add(panel2);
            Controls.Add(exit);
            Controls.Add(setGeoID);
            Controls.Add(geoID);
            Controls.Add(label6);
            Controls.Add(setLocale);
            Controls.Add(locale);
            Controls.Add(label5);
            Controls.Add(setTimezone);
            Controls.Add(timezone);
            Controls.Add(serialNum);
            Controls.Add(label3);
            Controls.Add(serialNumber);
            Controls.Add(ipAddress);
            Controls.Add(continueButton);
            Controls.Add(renameDevice);
            Controls.Add(setIP);
            Controls.Add(label4);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Undefined";
            TopMost = true;
            FormClosed += MainForm_Closed;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Run _run;
        private MainForm _main;
        private RadioButton standard;
        private RadioButton advanced;
        private RadioButton custom;
        private Button continueButton;
        private RadioButton hmi;
        private RadioButton tablet;
        private RadioButton other;
        private TextBox serialNumber;
        private TextBox ipAddress;
        private CheckBox setIP;
        private CheckBox renameDevice;
        private TextBox timezone;
        private CheckBox setTimezone;
        private TextBox locale;
        private CheckBox setLocale;
        private CheckBox setGeoID;
        private TextBox geoID;
        private Button exit;
        private Panel panel1;
        private Panel panel2;
        private TextBox subnetAddress;
    }
}
