namespace RobotPOC1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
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
            groupBox1 = new GroupBox();
            lblStatus = new Label();
            connectBtn = new Button();
            bluetoothScanBtn = new Button();
            bluetoothDevicesComboBox = new ComboBox();
            txtOutput = new TextBox();
            txtCommand = new TextBox();
            sendBtn = new Button();
            label1 = new Label();
            lblIr2Value = new Label();
            leftBtn = new Button();
            forwardBtn = new Button();
            rightBtn = new Button();
            reverseBtn = new Button();
            label2 = new Label();
            label3 = new Label();
            rotationAngleNumericBox = new NumericUpDown();
            moveDistasnceNumericBox = new NumericUpDown();
            groupBox2 = new GroupBox();
            LineFollowStartStop = new Button();
            groupBox3 = new GroupBox();
            lineSensorRightPanel = new Panel();
            lineSensorLeftPanel = new Panel();
            arrowLabel = new Label();
            label4 = new Label();
            blackWhiteThresholdNumberic = new NumericUpDown();
            leftLineSensorValueLabel = new Label();
            rightLineSensorValueLabel = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)rotationAngleNumericBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)moveDistasnceNumericBox).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)blackWhiteThresholdNumberic).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblStatus);
            groupBox1.Controls.Add(connectBtn);
            groupBox1.Controls.Add(bluetoothScanBtn);
            groupBox1.Controls.Add(bluetoothDevicesComboBox);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(277, 140);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Connect to Robot";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(6, 104);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "status... ";
            // 
            // connectBtn
            // 
            connectBtn.Location = new Point(163, 60);
            connectBtn.Name = "connectBtn";
            connectBtn.Size = new Size(94, 29);
            connectBtn.TabIndex = 2;
            connectBtn.Text = "Connect";
            connectBtn.UseVisualStyleBackColor = true;
            connectBtn.Click += connectBtn_Click;
            // 
            // bluetoothScanBtn
            // 
            bluetoothScanBtn.Location = new Point(6, 26);
            bluetoothScanBtn.Name = "bluetoothScanBtn";
            bluetoothScanBtn.Size = new Size(135, 29);
            bluetoothScanBtn.TabIndex = 1;
            bluetoothScanBtn.Text = "Scan Bluetooth";
            bluetoothScanBtn.UseVisualStyleBackColor = true;
            bluetoothScanBtn.Click += bluetoothScanBtn_Click;
            // 
            // bluetoothDevicesComboBox
            // 
            bluetoothDevicesComboBox.AllowDrop = true;
            bluetoothDevicesComboBox.Location = new Point(6, 61);
            bluetoothDevicesComboBox.Name = "bluetoothDevicesComboBox";
            bluetoothDevicesComboBox.Size = new Size(151, 28);
            bluetoothDevicesComboBox.TabIndex = 0;
            // 
            // txtOutput
            // 
            txtOutput.AcceptsReturn = true;
            txtOutput.Location = new Point(331, 26);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(351, 388);
            txtOutput.TabIndex = 1;
            // 
            // txtCommand
            // 
            txtCommand.Location = new Point(12, 146);
            txtCommand.Name = "txtCommand";
            txtCommand.Size = new Size(265, 27);
            txtCommand.TabIndex = 2;
            // 
            // sendBtn
            // 
            sendBtn.Location = new Point(135, 179);
            sendBtn.Name = "sendBtn";
            sendBtn.Size = new Size(142, 29);
            sendBtn.TabIndex = 3;
            sendBtn.Text = "Send Command";
            sendBtn.UseVisualStyleBackColor = true;
            sendBtn.Click += sendBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 285);
            label1.Name = "label1";
            label1.Size = new Size(153, 20);
            label1.TabIndex = 4;
            label1.Text = "Front sensor Distance:";
            // 
            // lblIr2Value
            // 
            lblIr2Value.AutoSize = true;
            lblIr2Value.Location = new Point(180, 285);
            lblIr2Value.Name = "lblIr2Value";
            lblIr2Value.Size = new Size(85, 20);
            lblIr2Value.TabIndex = 5;
            lblIr2Value.Text = "- No Data -";
            // 
            // leftBtn
            // 
            leftBtn.Font = new Font("Segoe UI", 30F);
            leftBtn.Location = new Point(692, 88);
            leftBtn.Name = "leftBtn";
            leftBtn.Size = new Size(64, 63);
            leftBtn.TabIndex = 6;
            leftBtn.Text = "↶";
            leftBtn.UseVisualStyleBackColor = true;
            // 
            // forwardBtn
            // 
            forwardBtn.Font = new Font("Segoe UI", 30F);
            forwardBtn.Location = new Point(762, 19);
            forwardBtn.Name = "forwardBtn";
            forwardBtn.Size = new Size(64, 63);
            forwardBtn.TabIndex = 8;
            forwardBtn.Text = "⇧";
            forwardBtn.UseVisualStyleBackColor = true;
            forwardBtn.Click += forwardBtn_Click;
            // 
            // rightBtn
            // 
            rightBtn.Font = new Font("Segoe UI", 30F);
            rightBtn.Location = new Point(832, 88);
            rightBtn.Name = "rightBtn";
            rightBtn.Size = new Size(64, 63);
            rightBtn.TabIndex = 9;
            rightBtn.Text = "↷";
            rightBtn.UseVisualStyleBackColor = true;
            rightBtn.Click += rightBtn_Click;
            // 
            // reverseBtn
            // 
            reverseBtn.Font = new Font("Segoe UI", 30F);
            reverseBtn.Location = new Point(762, 157);
            reverseBtn.Name = "reverseBtn";
            reverseBtn.Size = new Size(64, 63);
            reverseBtn.TabIndex = 10;
            reverseBtn.Text = "⇩";
            reverseBtn.UseVisualStyleBackColor = true;
            reverseBtn.Click += reverseBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(841, 22);
            label2.Name = "label2";
            label2.Size = new Size(108, 20);
            label2.TabIndex = 11;
            label2.Text = "Move distance:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(842, 55);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 12;
            label3.Text = "Rotation angle:";
            // 
            // rotationAngleNumericBox
            // 
            rotationAngleNumericBox.Location = new Point(973, 53);
            rotationAngleNumericBox.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            rotationAngleNumericBox.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            rotationAngleNumericBox.Name = "rotationAngleNumericBox";
            rotationAngleNumericBox.Size = new Size(150, 27);
            rotationAngleNumericBox.TabIndex = 14;
            rotationAngleNumericBox.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // moveDistasnceNumericBox
            // 
            moveDistasnceNumericBox.Location = new Point(973, 20);
            moveDistasnceNumericBox.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            moveDistasnceNumericBox.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            moveDistasnceNumericBox.Name = "moveDistasnceNumericBox";
            moveDistasnceNumericBox.Size = new Size(150, 27);
            moveDistasnceNumericBox.TabIndex = 15;
            moveDistasnceNumericBox.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(blackWhiteThresholdNumberic);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(LineFollowStartStop);
            groupBox2.Controls.Add(groupBox3);
            groupBox2.Location = new Point(692, 242);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(427, 196);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            groupBox2.Text = "Line Following";
            // 
            // LineFollowStartStop
            // 
            LineFollowStartStop.Location = new Point(7, 34);
            LineFollowStartStop.Name = "LineFollowStartStop";
            LineFollowStartStop.Size = new Size(197, 29);
            LineFollowStartStop.TabIndex = 1;
            LineFollowStartStop.Text = "Start Line Following";
            LineFollowStartStop.UseVisualStyleBackColor = true;
            LineFollowStartStop.Click += LineFollowStartStop_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rightLineSensorValueLabel);
            groupBox3.Controls.Add(leftLineSensorValueLabel);
            groupBox3.Controls.Add(lineSensorRightPanel);
            groupBox3.Controls.Add(lineSensorLeftPanel);
            groupBox3.Controls.Add(arrowLabel);
            groupBox3.Location = new Point(10, 74);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(194, 125);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Sensor values";
            // 
            // lineSensorRightPanel
            // 
            lineSensorRightPanel.Location = new Point(106, 57);
            lineSensorRightPanel.Name = "lineSensorRightPanel";
            lineSensorRightPanel.Size = new Size(31, 50);
            lineSensorRightPanel.TabIndex = 1;
            // 
            // lineSensorLeftPanel
            // 
            lineSensorLeftPanel.Location = new Point(23, 57);
            lineSensorLeftPanel.Name = "lineSensorLeftPanel";
            lineSensorLeftPanel.Size = new Size(31, 50);
            lineSensorLeftPanel.TabIndex = 0;
            // 
            // arrowLabel
            // 
            arrowLabel.AutoSize = true;
            arrowLabel.BackColor = Color.Transparent;
            arrowLabel.Font = new Font("Segoe UI", 40F);
            arrowLabel.Location = new Point(43, 18);
            arrowLabel.Name = "arrowLabel";
            arrowLabel.Size = new Size(81, 89);
            arrowLabel.TabIndex = 2;
            arrowLabel.Text = "⇧";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(210, 131);
            label4.Name = "label4";
            label4.Size = new Size(155, 20);
            label4.TabIndex = 2;
            label4.Text = "Black/white Threshold";
            // 
            // blackWhiteThresholdNumberic
            // 
            blackWhiteThresholdNumberic.Location = new Point(215, 154);
            blackWhiteThresholdNumberic.Name = "blackWhiteThresholdNumberic";
            blackWhiteThresholdNumberic.Size = new Size(150, 27);
            blackWhiteThresholdNumberic.TabIndex = 3;
            // 
            // leftLineSensorValueLabel
            // 
            leftLineSensorValueLabel.AutoSize = true;
            leftLineSensorValueLabel.Location = new Point(26, 34);
            leftLineSensorValueLabel.Name = "leftLineSensorValueLabel";
            leftLineSensorValueLabel.Size = new Size(16, 20);
            leftLineSensorValueLabel.TabIndex = 3;
            leftLineSensorValueLabel.Text = "?";
            // 
            // rightLineSensorValueLabel
            // 
            rightLineSensorValueLabel.AutoSize = true;
            rightLineSensorValueLabel.Location = new Point(107, 34);
            rightLineSensorValueLabel.Name = "rightLineSensorValueLabel";
            rightLineSensorValueLabel.Size = new Size(16, 20);
            rightLineSensorValueLabel.TabIndex = 4;
            rightLineSensorValueLabel.Text = "?";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 450);
            Controls.Add(groupBox2);
            Controls.Add(moveDistasnceNumericBox);
            Controls.Add(rotationAngleNumericBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(reverseBtn);
            Controls.Add(rightBtn);
            Controls.Add(forwardBtn);
            Controls.Add(leftBtn);
            Controls.Add(lblIr2Value);
            Controls.Add(label1);
            Controls.Add(sendBtn);
            Controls.Add(txtCommand);
            Controls.Add(txtOutput);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)rotationAngleNumericBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)moveDistasnceNumericBox).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)blackWhiteThresholdNumberic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox bluetoothDevicesComboBox;
        private Button bluetoothScanBtn;
        private TextBox txtOutput;
        private Button connectBtn;
        private TextBox txtCommand;
        private Button sendBtn;
        private Label lblStatus;
        private Label label1;
        private Label lblIr2Value;
        private Button leftBtn;
        private Button forwardBtn;
        private Button rightBtn;
        private Button reverseBtn;
        private Label label2;
        private Label label3;
        private NumericUpDown rotationAngleNumericBox;
        private NumericUpDown moveDistasnceNumericBox;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Panel lineSensorLeftPanel;
        private Panel lineSensorRightPanel;
        private Button LineFollowStartStop;
        private Label arrowLabel;
        private NumericUpDown blackWhiteThresholdNumberic;
        private Label label4;
        private Label rightLineSensorValueLabel;
        private Label leftLineSensorValueLabel;
    }
}
