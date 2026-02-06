namespace BRNETTACNET6.BRIntegratorApp.SMF_DEDUPE
{
    partial class frmDeDupeGetCIF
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDeDupeGetCIF));
            rtbApplicationStatus = new RichTextBox();
            notifyIcon1 = new NotifyIcon(components);
            btnStart = new Button();
            btnCopy = new Button();
            pictureBox1 = new PictureBox();
            lblAPICurrentStatus = new Label();
            btnStop = new Button();
            label3 = new Label();
            label1 = new Label();
            lblTimerStatus = new Label();
            lblCurrentStatusDesc = new Label();
            lblPendingCount = new Label();
            label4 = new Label();
            lblThreadCount = new Label();
            label5 = new Label();
            lblCurrentStatus = new Label();
            lblToolStatusDesc = new Label();
            lnkChkConfig = new LinkLabel();
            lblBatchStatus = new Label();
            btnConfiguration = new Button();
            panel1 = new Panel();
            label2 = new Label();
            lblStatus = new Label();
            copyBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // rtbApplicationStatus
            // 
            rtbApplicationStatus.Font = new Font("Times New Roman", 6F, FontStyle.Regular, GraphicsUnit.Point);
            rtbApplicationStatus.Location = new Point(10, 363);
            rtbApplicationStatus.Margin = new Padding(2);
            rtbApplicationStatus.Name = "rtbApplicationStatus";
            rtbApplicationStatus.Size = new Size(849, 261);
            rtbApplicationStatus.TabIndex = 51;
            rtbApplicationStatus.Text = "";
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "VFS - Equifax CB CCR";
            notifyIcon1.Visible = true;
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.Location = new Point(76, 16);
            btnStart.Margin = new Padding(3, 6, 3, 6);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(99, 34);
            btnStart.TabIndex = 46;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnCopy
            // 
            btnCopy.BackgroundImage = (Image)resources.GetObject("btnCopy.BackgroundImage");
            btnCopy.BackgroundImageLayout = ImageLayout.Center;
            btnCopy.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnCopy.Location = new Point(817, 365);
            btnCopy.Margin = new Padding(3, 6, 3, 6);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(38, 46);
            btnCopy.TabIndex = 57;
            btnCopy.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.ErrorImage = null;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(181, 82);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(54, 54);
            pictureBox1.TabIndex = 54;
            pictureBox1.TabStop = false;
            // 
            // lblAPICurrentStatus
            // 
            lblAPICurrentStatus.AutoSize = true;
            lblAPICurrentStatus.BackColor = Color.Transparent;
            lblAPICurrentStatus.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblAPICurrentStatus.ForeColor = Color.Red;
            lblAPICurrentStatus.Location = new Point(221, 94);
            lblAPICurrentStatus.Name = "lblAPICurrentStatus";
            lblAPICurrentStatus.Size = new Size(0, 18);
            lblAPICurrentStatus.TabIndex = 16;
            // 
            // btnStop
            // 
            btnStop.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnStop.Location = new Point(378, 16);
            btnStop.Margin = new Padding(3, 6, 3, 6);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(99, 34);
            btnStop.TabIndex = 47;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(69, 97);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 52;
            label3.Text = "Timer Status : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(302, 97);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(144, 20);
            label1.TabIndex = 55;
            label1.Text = "Batch Status(Sec) : ";
            // 
            // lblTimerStatus
            // 
            lblTimerStatus.AutoSize = true;
            lblTimerStatus.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblTimerStatus.Location = new Point(250, 89);
            lblTimerStatus.Margin = new Padding(2, 0, 2, 0);
            lblTimerStatus.Name = "lblTimerStatus";
            lblTimerStatus.Size = new Size(0, 35);
            lblTimerStatus.TabIndex = 53;
            lblTimerStatus.Visible = false;
            // 
            // lblCurrentStatusDesc
            // 
            lblCurrentStatusDesc.AutoSize = true;
            lblCurrentStatusDesc.BackColor = Color.Transparent;
            lblCurrentStatusDesc.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblCurrentStatusDesc.ForeColor = Color.ForestGreen;
            lblCurrentStatusDesc.Location = new Point(221, 61);
            lblCurrentStatusDesc.Name = "lblCurrentStatusDesc";
            lblCurrentStatusDesc.RightToLeft = RightToLeft.No;
            lblCurrentStatusDesc.Size = new Size(358, 18);
            lblCurrentStatusDesc.TabIndex = 14;
            lblCurrentStatusDesc.Text = "Calling the procedure retrieving the  record";
            lblCurrentStatusDesc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPendingCount
            // 
            lblPendingCount.AutoSize = true;
            lblPendingCount.BackColor = Color.Transparent;
            lblPendingCount.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblPendingCount.ForeColor = Color.FromArgb(0, 0, 192);
            lblPendingCount.Location = new Point(221, 157);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(88, 18);
            lblPendingCount.TabIndex = 20;
            lblPendingCount.Text = "Test Data";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Verdana", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(11, 154);
            label4.Name = "label4";
            label4.Size = new Size(216, 20);
            label4.TabIndex = 19;
            label4.Text = "Total Pending Count :";
            // 
            // lblThreadCount
            // 
            lblThreadCount.AutoSize = true;
            lblThreadCount.BackColor = Color.Transparent;
            lblThreadCount.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblThreadCount.ForeColor = Color.Fuchsia;
            lblThreadCount.Location = new Point(221, 127);
            lblThreadCount.Name = "lblThreadCount";
            lblThreadCount.Size = new Size(88, 18);
            lblThreadCount.TabIndex = 18;
            lblThreadCount.Text = "Test Data";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Verdana", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(73, 124);
            label5.Name = "label5";
            label5.Size = new Size(150, 20);
            label5.TabIndex = 17;
            label5.Text = "Thread Count :";
            // 
            // lblCurrentStatus
            // 
            lblCurrentStatus.AutoSize = true;
            lblCurrentStatus.BackColor = Color.Transparent;
            lblCurrentStatus.Font = new Font("Verdana", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            lblCurrentStatus.ForeColor = Color.Black;
            lblCurrentStatus.Location = new Point(64, 58);
            lblCurrentStatus.Name = "lblCurrentStatus";
            lblCurrentStatus.Size = new Size(160, 20);
            lblCurrentStatus.TabIndex = 12;
            lblCurrentStatus.Text = "Current Status :";
            // 
            // lblToolStatusDesc
            // 
            lblToolStatusDesc.AutoSize = true;
            lblToolStatusDesc.BackColor = Color.Transparent;
            lblToolStatusDesc.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblToolStatusDesc.ForeColor = Color.FromArgb(0, 192, 0);
            lblToolStatusDesc.Location = new Point(221, 29);
            lblToolStatusDesc.Name = "lblToolStatusDesc";
            lblToolStatusDesc.Size = new Size(88, 18);
            lblToolStatusDesc.TabIndex = 13;
            lblToolStatusDesc.Text = "Test Data";
            // 
            // lnkChkConfig
            // 
            lnkChkConfig.AutoSize = true;
            lnkChkConfig.Location = new Point(604, 129);
            lnkChkConfig.Name = "lnkChkConfig";
            lnkChkConfig.Size = new Size(173, 20);
            lnkChkConfig.TabIndex = 50;
            lnkChkConfig.TabStop = true;
            lnkChkConfig.Text = "Click To Check API Status";
            lnkChkConfig.LinkClicked += lnkChkConfig_LinkClicked;
            // 
            // lblBatchStatus
            // 
            lblBatchStatus.AutoSize = true;
            lblBatchStatus.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblBatchStatus.ForeColor = Color.DodgerBlue;
            lblBatchStatus.Location = new Point(448, 93);
            lblBatchStatus.Margin = new Padding(2, 0, 2, 0);
            lblBatchStatus.Name = "lblBatchStatus";
            lblBatchStatus.Size = new Size(76, 30);
            lblBatchStatus.TabIndex = 56;
            lblBatchStatus.Text = "label4";
            // 
            // btnConfiguration
            // 
            btnConfiguration.Font = new Font("Verdana", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnConfiguration.Location = new Point(662, 15);
            btnConfiguration.Margin = new Padding(3, 6, 3, 6);
            btnConfiguration.Name = "btnConfiguration";
            btnConfiguration.Size = new Size(146, 34);
            btnConfiguration.TabIndex = 49;
            btnConfiguration.Text = "Configuration";
            btnConfiguration.UseVisualStyleBackColor = true;
            btnConfiguration.Click += btnConfiguration_Click;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.AutoSize = true;
            panel1.BackColor = Color.FromArgb(224, 224, 224);
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblAPICurrentStatus);
            panel1.Controls.Add(lblCurrentStatusDesc);
            panel1.Controls.Add(lblPendingCount);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblThreadCount);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(lblCurrentStatus);
            panel1.Controls.Add(lblToolStatusDesc);
            panel1.Location = new Point(12, 166);
            panel1.Margin = new Padding(3, 6, 3, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(847, 190);
            panel1.TabIndex = 48;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Verdana", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(3, 91);
            label2.Name = "label2";
            label2.Size = new Size(223, 20);
            label2.TabIndex = 15;
            label2.Text = "API Exception Status :";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Verdana", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            lblStatus.ForeColor = Color.Black;
            lblStatus.Location = new Point(93, 26);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(131, 20);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Tool Status :";
            // 
            // copyBtn
            // 
            copyBtn.BackgroundImage = (Image)resources.GetObject("copyBtn.BackgroundImage");
            copyBtn.BackgroundImageLayout = ImageLayout.Center;
            copyBtn.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            copyBtn.Location = new Point(817, 368);
            copyBtn.Margin = new Padding(3, 6, 3, 6);
            copyBtn.Name = "copyBtn";
            copyBtn.Size = new Size(38, 46);
            copyBtn.TabIndex = 58;
            copyBtn.UseVisualStyleBackColor = true;
            copyBtn.Click += copyBtn_Click;
            // 
            // frmDeDupeGetCIF
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(868, 638);
            Controls.Add(copyBtn);
            Controls.Add(rtbApplicationStatus);
            Controls.Add(btnStart);
            Controls.Add(btnCopy);
            Controls.Add(pictureBox1);
            Controls.Add(btnStop);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(lblTimerStatus);
            Controls.Add(lnkChkConfig);
            Controls.Add(lblBatchStatus);
            Controls.Add(btnConfiguration);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmDeDupeGetCIF";
            Text = "GetCIF";
            Resize += frmDeDupeGetCIF_Resize;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbApplicationStatus;
        private NotifyIcon notifyIcon1;
        private Button btnStart;
        private Button btnCopy;
        private PictureBox pictureBox1;
        private Label lblAPICurrentStatus;
        private Button btnStop;
        private Label label3;
        private Label label1;
        private Label lblTimerStatus;
        private Label lblCurrentStatusDesc;
        private Label lblPendingCount;
        private Label label4;
        private Label lblThreadCount;
        private Label label5;
        private Label lblCurrentStatus;
        private Label lblToolStatusDesc;
        private LinkLabel lnkChkConfig;
        private Label lblBatchStatus;
        private Button btnConfiguration;
        private Panel panel1;
        private Label label2;
        private Label lblStatus;
        private Button copyBtn;
    }
}