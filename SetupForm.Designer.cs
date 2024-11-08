namespace OptimateConfigurationApp
{
    partial class SetupForm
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
            Label label2;
            Label label1;
            table = new TableLayoutPanel();
            zenonInstall = new CheckBox();
            sharkInstall = new CheckBox();
            scannerInstall = new CheckBox();
            windirInstall = new CheckBox();
            vncInstall = new CheckBox();
            adobeInstall = new CheckBox();
            zenFonts = new CheckBox();
            firewall = new CheckBox();
            powerPlan = new CheckBox();
            clearDesktop = new CheckBox();
            shortcuts = new CheckBox();
            autoZenon = new CheckBox();
            regeditLockdown = new CheckBox();
            regeditCustom = new CheckBox();
            continueButton = new Button();
            selectNone = new Button();
            selectAll = new Button();
            writeCache = new CheckBox();
            label2 = new Label();
            label1 = new Label();
            table.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(3, 4);
            label2.Name = "label2";
            label2.Size = new Size(152, 19);
            label2.TabIndex = 12;
            label2.Text = "Settings to configure:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(203, 4);
            label1.Name = "label1";
            label1.Size = new Size(140, 19);
            label1.TabIndex = 11;
            label1.Text = "Programs to install:";
            // 
            // table
            // 
            table.BackColor = Color.Transparent;
            table.ColumnCount = 3;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            table.Controls.Add(writeCache, 0, 9);
            table.Controls.Add(zenonInstall, 1, 1);
            table.Controls.Add(label2, 0, 0);
            table.Controls.Add(label1, 1, 0);
            table.Controls.Add(sharkInstall, 1, 6);
            table.Controls.Add(scannerInstall, 1, 5);
            table.Controls.Add(windirInstall, 1, 4);
            table.Controls.Add(vncInstall, 1, 3);
            table.Controls.Add(adobeInstall, 1, 2);
            table.Controls.Add(zenFonts, 0, 1);
            table.Controls.Add(firewall, 0, 2);
            table.Controls.Add(powerPlan, 0, 3);
            table.Controls.Add(clearDesktop, 0, 4);
            table.Controls.Add(shortcuts, 0, 6);
            table.Controls.Add(autoZenon, 0, 5);
            table.Controls.Add(regeditLockdown, 0, 7);
            table.Controls.Add(regeditCustom, 0, 8);
            table.Location = new Point(12, 12);
            table.Name = "table";
            table.RowCount = 10;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            table.Size = new Size(350, 252);
            table.TabIndex = 6;
            // 
            // zenonInstall
            // 
            zenonInstall.Anchor = AnchorStyles.Left;
            zenonInstall.AutoSize = true;
            zenonInstall.BackColor = Color.Transparent;
            zenonInstall.Cursor = Cursors.Hand;
            zenonInstall.Location = new Point(203, 30);
            zenonInstall.Name = "zenonInstall";
            zenonInstall.Size = new Size(139, 19);
            zenonInstall.TabIndex = 37;
            zenonInstall.Text = "Zenon Service Engine";
            zenonInstall.UseVisualStyleBackColor = false;
            // 
            // sharkInstall
            // 
            sharkInstall.Anchor = AnchorStyles.Left;
            sharkInstall.AutoSize = true;
            sharkInstall.BackColor = Color.Transparent;
            sharkInstall.Cursor = Cursors.Hand;
            sharkInstall.Location = new Point(203, 155);
            sharkInstall.Name = "sharkInstall";
            sharkInstall.Size = new Size(78, 19);
            sharkInstall.TabIndex = 10;
            sharkInstall.Text = "Wireshark";
            sharkInstall.UseVisualStyleBackColor = false;
            // 
            // scannerInstall
            // 
            scannerInstall.Anchor = AnchorStyles.Left;
            scannerInstall.AutoSize = true;
            scannerInstall.BackColor = Color.Transparent;
            scannerInstall.Cursor = Cursors.Hand;
            scannerInstall.Location = new Point(203, 130);
            scannerInstall.Name = "scannerInstall";
            scannerInstall.Size = new Size(116, 19);
            scannerInstall.TabIndex = 9;
            scannerInstall.Text = "Angry IP Scanner";
            scannerInstall.UseVisualStyleBackColor = false;
            // 
            // windirInstall
            // 
            windirInstall.Anchor = AnchorStyles.Left;
            windirInstall.AutoSize = true;
            windirInstall.BackColor = Color.Transparent;
            windirInstall.Cursor = Cursors.Hand;
            windirInstall.Location = new Point(203, 105);
            windirInstall.Name = "windirInstall";
            windirInstall.Size = new Size(82, 19);
            windirInstall.TabIndex = 8;
            windirInstall.Text = "WinDirStat";
            windirInstall.UseVisualStyleBackColor = false;
            // 
            // vncInstall
            // 
            vncInstall.Anchor = AnchorStyles.Left;
            vncInstall.AutoSize = true;
            vncInstall.BackColor = Color.Transparent;
            vncInstall.Cursor = Cursors.Hand;
            vncInstall.Location = new Point(203, 80);
            vncInstall.Name = "vncInstall";
            vncInstall.Size = new Size(88, 19);
            vncInstall.TabIndex = 6;
            vncInstall.Text = "VNC Viewer";
            vncInstall.UseVisualStyleBackColor = false;
            // 
            // adobeInstall
            // 
            adobeInstall.Anchor = AnchorStyles.Left;
            adobeInstall.AutoSize = true;
            adobeInstall.BackColor = Color.Transparent;
            adobeInstall.Cursor = Cursors.Hand;
            adobeInstall.Location = new Point(203, 55);
            adobeInstall.Name = "adobeInstall";
            adobeInstall.Size = new Size(119, 19);
            adobeInstall.TabIndex = 7;
            adobeInstall.Text = "Adobe Reader DC";
            adobeInstall.UseVisualStyleBackColor = false;
            // 
            // zenFonts
            // 
            zenFonts.Anchor = AnchorStyles.Left;
            zenFonts.AutoSize = true;
            zenFonts.BackColor = Color.Transparent;
            zenFonts.Cursor = Cursors.Hand;
            zenFonts.Location = new Point(3, 30);
            zenFonts.Name = "zenFonts";
            zenFonts.Size = new Size(176, 19);
            zenFonts.TabIndex = 22;
            zenFonts.Text = "Install Zenon Required Fonts";
            zenFonts.UseVisualStyleBackColor = false;
            // 
            // firewall
            // 
            firewall.Anchor = AnchorStyles.Left;
            firewall.AutoSize = true;
            firewall.BackColor = Color.Transparent;
            firewall.Cursor = Cursors.Hand;
            firewall.Location = new Point(3, 55);
            firewall.Name = "firewall";
            firewall.Size = new Size(174, 19);
            firewall.TabIndex = 21;
            firewall.Text = "Configure Windows Firewall";
            firewall.UseVisualStyleBackColor = false;
            // 
            // powerPlan
            // 
            powerPlan.Anchor = AnchorStyles.Left;
            powerPlan.AutoSize = true;
            powerPlan.BackColor = Color.Transparent;
            powerPlan.Cursor = Cursors.Hand;
            powerPlan.Location = new Point(3, 80);
            powerPlan.Name = "powerPlan";
            powerPlan.Size = new Size(117, 19);
            powerPlan.TabIndex = 13;
            powerPlan.Text = "Jones Power Plan";
            powerPlan.UseVisualStyleBackColor = false;
            // 
            // clearDesktop
            // 
            clearDesktop.Anchor = AnchorStyles.Left;
            clearDesktop.AutoSize = true;
            clearDesktop.BackColor = Color.Transparent;
            clearDesktop.Cursor = Cursors.Hand;
            clearDesktop.Location = new Point(3, 105);
            clearDesktop.Name = "clearDesktop";
            clearDesktop.Size = new Size(99, 19);
            clearDesktop.TabIndex = 15;
            clearDesktop.Text = "Clear Desktop";
            clearDesktop.UseVisualStyleBackColor = false;
            // 
            // shortcuts
            // 
            shortcuts.Anchor = AnchorStyles.Left;
            shortcuts.AutoSize = true;
            shortcuts.BackColor = Color.Transparent;
            shortcuts.Cursor = Cursors.Hand;
            shortcuts.Location = new Point(3, 155);
            shortcuts.Name = "shortcuts";
            shortcuts.Size = new Size(113, 19);
            shortcuts.TabIndex = 14;
            shortcuts.Text = "Create Shortcuts";
            shortcuts.UseVisualStyleBackColor = false;
            // 
            // autoZenon
            // 
            autoZenon.Anchor = AnchorStyles.Left;
            autoZenon.AutoSize = true;
            autoZenon.BackColor = Color.Transparent;
            autoZenon.Cursor = Cursors.Hand;
            autoZenon.Location = new Point(3, 130);
            autoZenon.Name = "autoZenon";
            autoZenon.Size = new Size(116, 19);
            autoZenon.TabIndex = 39;
            autoZenon.Text = "Auto Start Zenon";
            autoZenon.UseVisualStyleBackColor = false;
            // 
            // regeditLockdown
            // 
            regeditLockdown.Anchor = AnchorStyles.Left;
            regeditLockdown.AutoSize = true;
            regeditLockdown.BackColor = Color.Transparent;
            table.SetColumnSpan(regeditLockdown, 2);
            regeditLockdown.Cursor = Cursors.Hand;
            regeditLockdown.Location = new Point(3, 180);
            regeditLockdown.Name = "regeditLockdown";
            regeditLockdown.Size = new Size(210, 19);
            regeditLockdown.TabIndex = 35;
            regeditLockdown.Text = "Registry Modifications (Lockdown)";
            regeditLockdown.UseVisualStyleBackColor = false;
            // 
            // regeditCustom
            // 
            regeditCustom.Anchor = AnchorStyles.Left;
            regeditCustom.AutoSize = true;
            regeditCustom.BackColor = Color.Transparent;
            table.SetColumnSpan(regeditCustom, 2);
            regeditCustom.Cursor = Cursors.Hand;
            regeditCustom.Location = new Point(3, 205);
            regeditCustom.Name = "regeditCustom";
            regeditCustom.Size = new Size(237, 19);
            regeditCustom.TabIndex = 36;
            regeditCustom.Text = "Registry Modifications (Customizations)";
            regeditCustom.UseVisualStyleBackColor = false;
            // 
            // continueButton
            // 
            continueButton.Location = new Point(277, 275);
            continueButton.Name = "continueButton";
            continueButton.Size = new Size(85, 25);
            continueButton.TabIndex = 7;
            continueButton.Text = "Continue";
            continueButton.UseVisualStyleBackColor = true;
            continueButton.Click += continueButton_Click;
            // 
            // selectNone
            // 
            selectNone.Location = new Point(145, 275);
            selectNone.Name = "selectNone";
            selectNone.Size = new Size(85, 25);
            selectNone.TabIndex = 8;
            selectNone.Text = "Select None";
            selectNone.UseVisualStyleBackColor = true;
            selectNone.Click += selectNone_Click;
            // 
            // selectAll
            // 
            selectAll.Location = new Point(12, 275);
            selectAll.Name = "selectAll";
            selectAll.Size = new Size(85, 25);
            selectAll.TabIndex = 9;
            selectAll.Text = "Select All";
            selectAll.UseVisualStyleBackColor = true;
            selectAll.Click += selectAll_Click;
            // 
            // writeCache
            // 
            writeCache.Anchor = AnchorStyles.Left;
            writeCache.AutoSize = true;
            writeCache.BackColor = Color.Transparent;
            writeCache.Cursor = Cursors.Hand;
            writeCache.Location = new Point(3, 230);
            writeCache.Name = "writeCache";
            writeCache.Size = new Size(131, 19);
            writeCache.TabIndex = 40;
            writeCache.Text = "Disable Write Cache";
            writeCache.UseVisualStyleBackColor = false;
            // 
            // SetupForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(374, 311);
            Controls.Add(selectAll);
            Controls.Add(selectNone);
            Controls.Add(continueButton);
            Controls.Add(table);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SetupForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Undefined";
            TopMost = true;
            FormClosed += SetupForm_Closed;
            table.ResumeLayout(false);
            table.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Run _run;
        private MainForm _main;
        private TableLayoutPanel table;
        public CheckBox sharkInstall;
        public CheckBox vncInstall;
        public CheckBox windirInstall;
        public CheckBox scannerInstall;
        public CheckBox adobeInstall;
        public CheckBox clearDesktop;
        public CheckBox shortcuts;
        public CheckBox powerPlan;
        public CheckBox firewall;
        public CheckBox zenFonts;
        public CheckBox regeditLockdown;
        public CheckBox regeditCustom;
        private Button continueButton;
        private Button selectNone;
        private Button selectAll;
        public CheckBox zenonInstall;
        public CheckBox autoZenon;
        public CheckBox writeCache;
    }
}