namespace DnsTunnelScanner
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            btnPause = new Button();
            numRandomCount = new NumericUpDown();
            chkRandom = new CheckBox();
            btnStartStop = new Button();
            label4 = new Label();
            btnBrowse = new Button();
            numParallelism = new NumericUpDown();
            numTimeout = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            txtDomain = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnShowLogs = new Button();
            btnClear = new Button();
            btnSave = new Button();
            dgvDnsList = new DataGridView();
            progressBar1 = new ProgressBar();
            lblStatus = new Label();
            rtbLog = new RichTextBox();
            lblTotal = new Label();
            lblChecked = new Label();
            lblSuccess = new Label();
            lblFail = new Label();
            uiUpdateTimer = new System.Windows.Forms.Timer(components);
            btnSaveProject = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRandomCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numParallelism).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTimeout).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDnsList).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnPause);
            groupBox1.Controls.Add(numRandomCount);
            groupBox1.Controls.Add(chkRandom);
            groupBox1.Controls.Add(btnStartStop);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnBrowse);
            groupBox1.Controls.Add(numParallelism);
            groupBox1.Controls.Add(numTimeout);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtDomain);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(473, 233);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Setting";
            // 
            // btnPause
            // 
            btnPause.Location = new Point(279, 183);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(177, 32);
            btnPause.TabIndex = 10;
            btnPause.Text = "Pause Scan";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // numRandomCount
            // 
            numRandomCount.Location = new Point(291, 64);
            numRandomCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numRandomCount.Name = "numRandomCount";
            numRandomCount.Size = new Size(165, 27);
            numRandomCount.TabIndex = 9;
            // 
            // chkRandom
            // 
            chkRandom.AutoSize = true;
            chkRandom.Location = new Point(70, 64);
            chkRandom.Name = "chkRandom";
            chkRandom.Size = new Size(215, 24);
            chkRandom.TabIndex = 8;
            chkRandom.Text = "Random Selection per CIDR";
            chkRandom.UseVisualStyleBackColor = true;
            // 
            // btnStartStop
            // 
            btnStartStop.Location = new Point(279, 145);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(177, 32);
            btnStartStop.TabIndex = 7;
            btnStartStop.Text = "Start Scan";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 30);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 6;
            label4.Text = "CIDR File :";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(152, 26);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(305, 29);
            btnBrowse.TabIndex = 1;
            btnBrowse.Text = "Browse And Select";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // numParallelism
            // 
            numParallelism.Location = new Point(151, 178);
            numParallelism.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numParallelism.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numParallelism.Name = "numParallelism";
            numParallelism.Size = new Size(122, 27);
            numParallelism.TabIndex = 5;
            numParallelism.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // numTimeout
            // 
            numTimeout.Location = new Point(152, 145);
            numTimeout.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numTimeout.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numTimeout.Name = "numTimeout";
            numTimeout.Size = new Size(122, 27);
            numTimeout.TabIndex = 4;
            numTimeout.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 180);
            label3.Name = "label3";
            label3.Size = new Size(119, 20);
            label3.TabIndex = 3;
            label3.Text = "Max Parallelism :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 145);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 2;
            label2.Text = "Timeout (ms) :";
            // 
            // txtDomain
            // 
            txtDomain.Location = new Point(152, 108);
            txtDomain.Name = "txtDomain";
            txtDomain.PlaceholderText = "s.yourdomain.com";
            txtDomain.Size = new Size(305, 27);
            txtDomain.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 111);
            label1.Name = "label1";
            label1.Size = new Size(132, 20);
            label1.TabIndex = 0;
            label1.Text = "Domain To Check :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnShowLogs);
            groupBox2.Controls.Add(btnClear);
            groupBox2.Controls.Add(btnSave);
            groupBox2.Controls.Add(dgvDnsList);
            groupBox2.Location = new Point(9, 251);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(475, 314);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dns List";
            // 
            // btnShowLogs
            // 
            btnShowLogs.Location = new Point(271, 275);
            btnShowLogs.Name = "btnShowLogs";
            btnShowLogs.Size = new Size(94, 29);
            btnShowLogs.TabIndex = 3;
            btnShowLogs.Text = "Show Logs";
            btnShowLogs.UseVisualStyleBackColor = true;
            btnShowLogs.Click += btnShowLogs_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(369, 275);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear List";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(6, 275);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save IPs";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // dgvDnsList
            // 
            dgvDnsList.AllowUserToAddRows = false;
            dgvDnsList.AllowUserToDeleteRows = false;
            dgvDnsList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDnsList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDnsList.Location = new Point(9, 26);
            dgvDnsList.Name = "dgvDnsList";
            dgvDnsList.ReadOnly = true;
            dgvDnsList.RowHeadersWidth = 51;
            dgvDnsList.Size = new Size(454, 238);
            dgvDnsList.TabIndex = 0;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(10, 576);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(475, 29);
            progressBar1.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Enabled = false;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.Location = new Point(10, 616);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(213, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Coded By y4shar@gmail.com";
            // 
            // rtbLog
            // 
            rtbLog.Location = new Point(493, 100);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(497, 505);
            rtbLog.TabIndex = 4;
            rtbLog.Text = "";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(495, 37);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(49, 20);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total :";
            // 
            // lblChecked
            // 
            lblChecked.AutoSize = true;
            lblChecked.Location = new Point(493, 69);
            lblChecked.Name = "lblChecked";
            lblChecked.Size = new Size(72, 20);
            lblChecked.TabIndex = 6;
            lblChecked.Text = "Checked :";
            // 
            // lblSuccess
            // 
            lblSuccess.AutoSize = true;
            lblSuccess.Location = new Point(774, 69);
            lblSuccess.Name = "lblSuccess";
            lblSuccess.Size = new Size(70, 20);
            lblSuccess.TabIndex = 7;
            lblSuccess.Text = "Success : ";
            // 
            // lblFail
            // 
            lblFail.AutoSize = true;
            lblFail.Location = new Point(774, 38);
            lblFail.Name = "lblFail";
            lblFail.Size = new Size(42, 20);
            lblFail.TabIndex = 8;
            lblFail.Text = "Fail : ";
            // 
            // btnSaveProject
            // 
            btnSaveProject.Location = new Point(493, 609);
            btnSaveProject.Name = "btnSaveProject";
            btnSaveProject.Size = new Size(497, 32);
            btnSaveProject.TabIndex = 11;
            btnSaveProject.Text = "Save Remaining Project";
            btnSaveProject.UseVisualStyleBackColor = true;
            btnSaveProject.Click += btnSaveProject_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 647);
            Controls.Add(btnSaveProject);
            Controls.Add(lblFail);
            Controls.Add(lblSuccess);
            Controls.Add(lblChecked);
            Controls.Add(lblTotal);
            Controls.Add(rtbLog);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dns Tunnel Scanner ";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRandomCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numParallelism).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTimeout).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDnsList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private TextBox txtDomain;
        private Label label1;
        private Button btnBrowse;
        private NumericUpDown numParallelism;
        private NumericUpDown numTimeout;
        private Label label4;
        private GroupBox groupBox2;
        private DataGridView dgvDnsList;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private Button btnStartStop;
        private Button button3;
        private Button button2;
        private ProgressBar progressBar1;
        private Label lblStatus;
        private Button btnSave;
        private Button btnClear;
        private Button btnShowLogs;
        private RichTextBox rtbLog;
        private Label lblTotal;
        private Label lblChecked;
        private Label lblSuccess;
        private Label lblFail;
        private System.Windows.Forms.Timer uiUpdateTimer;
        private NumericUpDown numRandomCount;
        private CheckBox chkRandom;
        private Button btnPause;
        private Button btnSaveProject;
    }
}