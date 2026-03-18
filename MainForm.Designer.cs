namespace Experiment6
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            SeeSharpTools.JY.GUI.EasyChartXSeries easyChartXSeries5 = new SeeSharpTools.JY.GUI.EasyChartXSeries();
            this.titleLabel = new System.Windows.Forms.Label();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.aiChnCheckedListBox = new System.Windows.Forms.CheckedListBox();
            this.selectedDDSComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.knobControlValueLabel = new System.Windows.Forms.Label();
            this.knobLabel = new System.Windows.Forms.Label();
            this.openFolderDlgButton = new System.Windows.Forms.Button();
            this.pathTextBox = new System.Windows.Forms.TextBox();
            this.quitButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.knobControl = new SeeSharpTools.JY.GUI.KnobControl();
            this.expSelectionLabel = new System.Windows.Forms.Label();
            this.expComboBox = new System.Windows.Forms.ComboBox();
            this.mainTabControl = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabControl2_1 = new System.Windows.Forms.TabControl();
            this.tabPage2_1 = new System.Windows.Forms.TabPage();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.tabPage2_2 = new System.Windows.Forms.TabPage();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.tabPage2_3 = new System.Windows.Forms.TabPage();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.easyChartX = new SeeSharpTools.JY.GUI.EasyChartX();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.aiTimer = new System.Windows.Forms.Timer(this.components);
            this.groupBox.SuspendLayout();
            this.mainTabControl.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabControl2_1.SuspendLayout();
            this.tabPage2_1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.tabPage2_2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.tabPage2_3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(29)))), ((int)(((byte)(34)))));
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(1084, 24);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Lab-机电传感器:移相器、相敏检波实验";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox
            // 
            this.groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox.Controls.Add(this.aiChnCheckedListBox);
            this.groupBox.Controls.Add(this.selectedDDSComboBox);
            this.groupBox.Controls.Add(this.label1);
            this.groupBox.Controls.Add(this.knobControlValueLabel);
            this.groupBox.Controls.Add(this.knobLabel);
            this.groupBox.Controls.Add(this.openFolderDlgButton);
            this.groupBox.Controls.Add(this.pathTextBox);
            this.groupBox.Controls.Add(this.quitButton);
            this.groupBox.Controls.Add(this.saveButton);
            this.groupBox.Controls.Add(this.startButton);
            this.groupBox.Controls.Add(this.label4);
            this.groupBox.Controls.Add(this.label3);
            this.groupBox.Controls.Add(this.knobControl);
            this.groupBox.Controls.Add(this.expSelectionLabel);
            this.groupBox.Controls.Add(this.expComboBox);
            this.groupBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox.Location = new System.Drawing.Point(799, 47);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(273, 498);
            this.groupBox.TabIndex = 4;
            this.groupBox.TabStop = false;
            // 
            // aiChnCheckedListBox
            // 
            this.aiChnCheckedListBox.FormattingEnabled = true;
            this.aiChnCheckedListBox.Items.AddRange(new object[] {
            "ai0",
            "ai1",
            "ai2",
            "ai3",
            "ai4",
            "ai5",
            "ai6",
            "ai7",
            "ai8",
            "ai9",
            "ai10",
            "ai11",
            "ai12",
            "ai13",
            "ai14",
            "ai15"});
            this.aiChnCheckedListBox.Location = new System.Drawing.Point(10, 229);
            this.aiChnCheckedListBox.Name = "aiChnCheckedListBox";
            this.aiChnCheckedListBox.Size = new System.Drawing.Size(257, 68);
            this.aiChnCheckedListBox.TabIndex = 25;
            // 
            // selectedDDSComboBox
            // 
            this.selectedDDSComboBox.FormattingEnabled = true;
            this.selectedDDSComboBox.Items.AddRange(new object[] {
            "DDS0",
            "DDS1"});
            this.selectedDDSComboBox.Location = new System.Drawing.Point(6, 331);
            this.selectedDDSComboBox.Name = "selectedDDSComboBox";
            this.selectedDDSComboBox.Size = new System.Drawing.Size(261, 20);
            this.selectedDDSComboBox.TabIndex = 24;
            this.selectedDDSComboBox.SelectedIndexChanged += new System.EventHandler(this.selectedDDSComboBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 316);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 12);
            this.label1.TabIndex = 23;
            this.label1.Text = "DDS通道";
            // 
            // knobControlValueLabel
            // 
            this.knobControlValueLabel.AutoSize = true;
            this.knobControlValueLabel.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.knobControlValueLabel.Location = new System.Drawing.Point(181, 170);
            this.knobControlValueLabel.Name = "knobControlValueLabel";
            this.knobControlValueLabel.Size = new System.Drawing.Size(0, 12);
            this.knobControlValueLabel.TabIndex = 22;
            // 
            // knobLabel
            // 
            this.knobLabel.AutoSize = true;
            this.knobLabel.Location = new System.Drawing.Point(8, 63);
            this.knobLabel.Name = "knobLabel";
            this.knobLabel.Size = new System.Drawing.Size(53, 12);
            this.knobLabel.TabIndex = 5;
            this.knobLabel.Text = "输入频率";
            // 
            // openFolderDlgButton
            // 
            this.openFolderDlgButton.Location = new System.Drawing.Point(228, 374);
            this.openFolderDlgButton.Name = "openFolderDlgButton";
            this.openFolderDlgButton.Size = new System.Drawing.Size(39, 21);
            this.openFolderDlgButton.TabIndex = 21;
            this.openFolderDlgButton.Text = "...";
            this.openFolderDlgButton.UseVisualStyleBackColor = true;
            this.openFolderDlgButton.Click += new System.EventHandler(this.openFolderDlgButton_Click);
            // 
            // pathTextBox
            // 
            this.pathTextBox.Location = new System.Drawing.Point(6, 374);
            this.pathTextBox.Name = "pathTextBox";
            this.pathTextBox.Size = new System.Drawing.Size(216, 21);
            this.pathTextBox.TabIndex = 20;
            // 
            // quitButton
            // 
            this.quitButton.ForeColor = System.Drawing.Color.Firebrick;
            this.quitButton.Location = new System.Drawing.Point(6, 468);
            this.quitButton.Name = "quitButton";
            this.quitButton.Size = new System.Drawing.Size(261, 23);
            this.quitButton.TabIndex = 18;
            this.quitButton.Text = "退出";
            this.quitButton.UseVisualStyleBackColor = true;
            this.quitButton.Click += new System.EventHandler(this.quitButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.saveButton.Location = new System.Drawing.Point(6, 439);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(261, 23);
            this.saveButton.TabIndex = 17;
            this.saveButton.Text = "存储";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(6, 408);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(261, 23);
            this.startButton.TabIndex = 14;
            this.startButton.Text = "开始";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 359);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 11;
            this.label4.Text = "保存路径";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 10;
            this.label3.Text = "AI采集通道";
            // 
            // knobControl
            // 
            this.knobControl.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.knobControl.ImeMode = System.Windows.Forms.ImeMode.On;
            this.knobControl.IsTextShow = true;
            this.knobControl.KnobColor = System.Drawing.SystemColors.Control;
            this.knobControl.Location = new System.Drawing.Point(37, 63);
            this.knobControl.Max = 5000D;
            this.knobControl.Min = 1000D;
            this.knobControl.Name = "knobControl";
            this.knobControl.NumberOfDivisions = 4;
            this.knobControl.Size = new System.Drawing.Size(158, 158);
            this.knobControl.TabIndex = 9;
            this.knobControl.TextDecimals = 0;
            this.knobControl.TickWidth = 5;
            this.knobControl.Value = 1000D;
            this.knobControl.Valuedecimals = 0;
            this.knobControl.ValueChanged += new SeeSharpTools.JY.GUI.ValueChangedEventHandler(this.knobControl_ValueChanged);
            // 
            // expSelectionLabel
            // 
            this.expSelectionLabel.AutoSize = true;
            this.expSelectionLabel.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.expSelectionLabel.Location = new System.Drawing.Point(8, 11);
            this.expSelectionLabel.Name = "expSelectionLabel";
            this.expSelectionLabel.Size = new System.Drawing.Size(57, 12);
            this.expSelectionLabel.TabIndex = 1;
            this.expSelectionLabel.Text = "实验选择";
            // 
            // expComboBox
            // 
            this.expComboBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.expComboBox.Font = new System.Drawing.Font("黑体", 9F);
            this.expComboBox.FormattingEnabled = true;
            this.expComboBox.Items.AddRange(new object[] {
            "移相器实验",
            "跟随、倒相实验",
            "检波实验"});
            this.expComboBox.Location = new System.Drawing.Point(6, 29);
            this.expComboBox.Name = "expComboBox";
            this.expComboBox.Size = new System.Drawing.Size(261, 20);
            this.expComboBox.TabIndex = 0;
            this.expComboBox.SelectedIndexChanged += new System.EventHandler(this.expComboBox_SelectedIndexChanged);
            // 
            // mainTabControl
            // 
            this.mainTabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainTabControl.Controls.Add(this.tabPage2);
            this.mainTabControl.Controls.Add(this.tabPage3);
            this.mainTabControl.Font = new System.Drawing.Font("黑体", 9F);
            this.mainTabControl.Location = new System.Drawing.Point(5, 35);
            this.mainTabControl.Name = "mainTabControl";
            this.mainTabControl.SelectedIndex = 0;
            this.mainTabControl.Size = new System.Drawing.Size(788, 514);
            this.mainTabControl.TabIndex = 3;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tabControl2_1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(780, 488);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "电路连线";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabControl2_1
            // 
            this.tabControl2_1.Controls.Add(this.tabPage2_1);
            this.tabControl2_1.Controls.Add(this.tabPage2_2);
            this.tabControl2_1.Controls.Add(this.tabPage2_3);
            this.tabControl2_1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2_1.Font = new System.Drawing.Font("黑体", 8.5F, System.Drawing.FontStyle.Italic);
            this.tabControl2_1.Location = new System.Drawing.Point(3, 3);
            this.tabControl2_1.Name = "tabControl2_1";
            this.tabControl2_1.SelectedIndex = 0;
            this.tabControl2_1.Size = new System.Drawing.Size(774, 482);
            this.tabControl2_1.TabIndex = 1;
            // 
            // tabPage2_1
            // 
            this.tabPage2_1.Controls.Add(this.pictureBox4);
            this.tabPage2_1.Location = new System.Drawing.Point(4, 21);
            this.tabPage2_1.Name = "tabPage2_1";
            this.tabPage2_1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2_1.Size = new System.Drawing.Size(766, 457);
            this.tabPage2_1.TabIndex = 0;
            this.tabPage2_1.Text = "移相器实验";
            this.tabPage2_1.UseVisualStyleBackColor = true;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox4.Image = global::Experiment6.Properties.Resources.image1;
            this.pictureBox4.Location = new System.Drawing.Point(3, 3);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(760, 451);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 0;
            this.pictureBox4.TabStop = false;
            // 
            // tabPage2_2
            // 
            this.tabPage2_2.Controls.Add(this.pictureBox5);
            this.tabPage2_2.Location = new System.Drawing.Point(4, 21);
            this.tabPage2_2.Name = "tabPage2_2";
            this.tabPage2_2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2_2.Size = new System.Drawing.Size(766, 457);
            this.tabPage2_2.TabIndex = 1;
            this.tabPage2_2.Text = "跟随、倒相实验";
            this.tabPage2_2.UseVisualStyleBackColor = true;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox5.Image = global::Experiment6.Properties.Resources.image2;
            this.pictureBox5.Location = new System.Drawing.Point(3, 3);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(760, 451);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 0;
            this.pictureBox5.TabStop = false;
            // 
            // tabPage2_3
            // 
            this.tabPage2_3.Controls.Add(this.pictureBox6);
            this.tabPage2_3.Location = new System.Drawing.Point(4, 21);
            this.tabPage2_3.Name = "tabPage2_3";
            this.tabPage2_3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2_3.Size = new System.Drawing.Size(766, 457);
            this.tabPage2_3.TabIndex = 2;
            this.tabPage2_3.Text = "检波实验";
            this.tabPage2_3.UseVisualStyleBackColor = true;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox6.Image = global::Experiment6.Properties.Resources.image3;
            this.pictureBox6.Location = new System.Drawing.Point(3, 3);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(760, 451);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 0;
            this.pictureBox6.TabStop = false;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.easyChartX);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(780, 488);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "观察";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // easyChartX
            // 
            this.easyChartX.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.easyChartX.AutoClear = true;
            this.easyChartX.AxisX.AutoScale = true;
            this.easyChartX.AxisX.AutoScalingMode = SeeSharpTools.JY.GUI.EasyChartXAxis.AutoScaleMode.ByWholeNumbers;
            this.easyChartX.AxisX.AutoZoomReset = false;
            this.easyChartX.AxisX.Color = System.Drawing.Color.Black;
            this.easyChartX.AxisX.InitWithScaleView = false;
            this.easyChartX.AxisX.IsLogarithmic = false;
            this.easyChartX.AxisX.LabelAngle = 0;
            this.easyChartX.AxisX.LabelEnabled = true;
            this.easyChartX.AxisX.LabelFormat = null;
            this.easyChartX.AxisX.LogarithmBase = 10D;
            this.easyChartX.AxisX.LogLabelStyle = SeeSharpTools.JY.GUI.EasyChartXAxis.LogarithmicLabelStyle.E2;
            this.easyChartX.AxisX.MajorGridColor = System.Drawing.Color.Black;
            this.easyChartX.AxisX.MajorGridCount = -1;
            this.easyChartX.AxisX.MajorGridEnabled = true;
            this.easyChartX.AxisX.MajorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.Dash;
            this.easyChartX.AxisX.MaxGridCountPerPixel = 0.012D;
            this.easyChartX.AxisX.Maximum = 1000D;
            this.easyChartX.AxisX.MinGridCountPerPixel = 0.004D;
            this.easyChartX.AxisX.Minimum = 0D;
            this.easyChartX.AxisX.MinorGridColor = System.Drawing.Color.DimGray;
            this.easyChartX.AxisX.MinorGridEnabled = false;
            this.easyChartX.AxisX.MinorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.DashDot;
            this.easyChartX.AxisX.ShowLogarithmicLines = false;
            this.easyChartX.AxisX.TickLineColor = System.Drawing.Color.Black;
            this.easyChartX.AxisX.TickWidth = 1F;
            this.easyChartX.AxisX.Title = "";
            this.easyChartX.AxisX.TitleOrientation = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextOrientation.Auto;
            this.easyChartX.AxisX.TitlePosition = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextPosition.Center;
            this.easyChartX.AxisX.ViewMaximum = 1000D;
            this.easyChartX.AxisX.ViewMinimum = 0D;
            this.easyChartX.AxisX2.AutoScale = true;
            this.easyChartX.AxisX2.AutoScalingMode = SeeSharpTools.JY.GUI.EasyChartXAxis.AutoScaleMode.ByWholeNumbers;
            this.easyChartX.AxisX2.AutoZoomReset = false;
            this.easyChartX.AxisX2.Color = System.Drawing.Color.Black;
            this.easyChartX.AxisX2.InitWithScaleView = false;
            this.easyChartX.AxisX2.IsLogarithmic = false;
            this.easyChartX.AxisX2.LabelAngle = 0;
            this.easyChartX.AxisX2.LabelEnabled = true;
            this.easyChartX.AxisX2.LabelFormat = null;
            this.easyChartX.AxisX2.LogarithmBase = 10D;
            this.easyChartX.AxisX2.LogLabelStyle = SeeSharpTools.JY.GUI.EasyChartXAxis.LogarithmicLabelStyle.E2;
            this.easyChartX.AxisX2.MajorGridColor = System.Drawing.Color.Black;
            this.easyChartX.AxisX2.MajorGridCount = -1;
            this.easyChartX.AxisX2.MajorGridEnabled = true;
            this.easyChartX.AxisX2.MajorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.Dash;
            this.easyChartX.AxisX2.MaxGridCountPerPixel = 0.012D;
            this.easyChartX.AxisX2.Maximum = 1000D;
            this.easyChartX.AxisX2.MinGridCountPerPixel = 0.004D;
            this.easyChartX.AxisX2.Minimum = 0D;
            this.easyChartX.AxisX2.MinorGridColor = System.Drawing.Color.DimGray;
            this.easyChartX.AxisX2.MinorGridEnabled = false;
            this.easyChartX.AxisX2.MinorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.DashDot;
            this.easyChartX.AxisX2.ShowLogarithmicLines = false;
            this.easyChartX.AxisX2.TickLineColor = System.Drawing.Color.Black;
            this.easyChartX.AxisX2.TickWidth = 1F;
            this.easyChartX.AxisX2.Title = "";
            this.easyChartX.AxisX2.TitleOrientation = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextOrientation.Auto;
            this.easyChartX.AxisX2.TitlePosition = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextPosition.Center;
            this.easyChartX.AxisX2.ViewMaximum = 1000D;
            this.easyChartX.AxisX2.ViewMinimum = 0D;
            this.easyChartX.AxisY.AutoScale = true;
            this.easyChartX.AxisY.AutoScalingMode = SeeSharpTools.JY.GUI.EasyChartXAxis.AutoScaleMode.ByWholeNumbers;
            this.easyChartX.AxisY.AutoZoomReset = false;
            this.easyChartX.AxisY.Color = System.Drawing.Color.Black;
            this.easyChartX.AxisY.InitWithScaleView = false;
            this.easyChartX.AxisY.IsLogarithmic = false;
            this.easyChartX.AxisY.LabelAngle = 0;
            this.easyChartX.AxisY.LabelEnabled = true;
            this.easyChartX.AxisY.LabelFormat = null;
            this.easyChartX.AxisY.LogarithmBase = 10D;
            this.easyChartX.AxisY.LogLabelStyle = SeeSharpTools.JY.GUI.EasyChartXAxis.LogarithmicLabelStyle.E2;
            this.easyChartX.AxisY.MajorGridColor = System.Drawing.Color.Black;
            this.easyChartX.AxisY.MajorGridCount = 10;
            this.easyChartX.AxisY.MajorGridEnabled = true;
            this.easyChartX.AxisY.MajorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.Dash;
            this.easyChartX.AxisY.MaxGridCountPerPixel = 0.012D;
            this.easyChartX.AxisY.Maximum = 10D;
            this.easyChartX.AxisY.MinGridCountPerPixel = 0.004D;
            this.easyChartX.AxisY.Minimum = 0.5D;
            this.easyChartX.AxisY.MinorGridColor = System.Drawing.Color.DimGray;
            this.easyChartX.AxisY.MinorGridEnabled = false;
            this.easyChartX.AxisY.MinorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.DashDot;
            this.easyChartX.AxisY.ShowLogarithmicLines = false;
            this.easyChartX.AxisY.TickLineColor = System.Drawing.Color.Black;
            this.easyChartX.AxisY.TickWidth = 1F;
            this.easyChartX.AxisY.Title = "";
            this.easyChartX.AxisY.TitleOrientation = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextOrientation.Auto;
            this.easyChartX.AxisY.TitlePosition = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextPosition.Center;
            this.easyChartX.AxisY.ViewMaximum = 3.5D;
            this.easyChartX.AxisY.ViewMinimum = 0.5D;
            this.easyChartX.AxisY2.AutoScale = true;
            this.easyChartX.AxisY2.AutoScalingMode = SeeSharpTools.JY.GUI.EasyChartXAxis.AutoScaleMode.ByWholeNumbers;
            this.easyChartX.AxisY2.AutoZoomReset = false;
            this.easyChartX.AxisY2.Color = System.Drawing.Color.Black;
            this.easyChartX.AxisY2.InitWithScaleView = false;
            this.easyChartX.AxisY2.IsLogarithmic = false;
            this.easyChartX.AxisY2.LabelAngle = 0;
            this.easyChartX.AxisY2.LabelEnabled = true;
            this.easyChartX.AxisY2.LabelFormat = null;
            this.easyChartX.AxisY2.LogarithmBase = 10D;
            this.easyChartX.AxisY2.LogLabelStyle = SeeSharpTools.JY.GUI.EasyChartXAxis.LogarithmicLabelStyle.E2;
            this.easyChartX.AxisY2.MajorGridColor = System.Drawing.Color.Black;
            this.easyChartX.AxisY2.MajorGridCount = 10;
            this.easyChartX.AxisY2.MajorGridEnabled = true;
            this.easyChartX.AxisY2.MajorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.Dash;
            this.easyChartX.AxisY2.MaxGridCountPerPixel = 0.012D;
            this.easyChartX.AxisY2.Maximum = 3.5D;
            this.easyChartX.AxisY2.MinGridCountPerPixel = 0.004D;
            this.easyChartX.AxisY2.Minimum = 0.5D;
            this.easyChartX.AxisY2.MinorGridColor = System.Drawing.Color.DimGray;
            this.easyChartX.AxisY2.MinorGridEnabled = false;
            this.easyChartX.AxisY2.MinorGridType = SeeSharpTools.JY.GUI.EasyChartXAxis.GridStyle.DashDot;
            this.easyChartX.AxisY2.ShowLogarithmicLines = false;
            this.easyChartX.AxisY2.TickLineColor = System.Drawing.Color.Black;
            this.easyChartX.AxisY2.TickWidth = 1F;
            this.easyChartX.AxisY2.Title = "";
            this.easyChartX.AxisY2.TitleOrientation = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextOrientation.Auto;
            this.easyChartX.AxisY2.TitlePosition = SeeSharpTools.JY.GUI.EasyChartXAxis.AxisTextPosition.Center;
            this.easyChartX.AxisY2.ViewMaximum = 3.5D;
            this.easyChartX.AxisY2.ViewMinimum = 0.5D;
            this.easyChartX.BackColor = System.Drawing.SystemColors.ControlLight;
            this.easyChartX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.easyChartX.ChartAreaBackColor = System.Drawing.Color.Empty;
            this.easyChartX.Cumulitive = false;
            this.easyChartX.GradientStyle = SeeSharpTools.JY.GUI.EasyChartX.ChartGradientStyle.None;
            this.easyChartX.LegendBackColor = System.Drawing.Color.Transparent;
            this.easyChartX.LegendFont = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.easyChartX.LegendForeColor = System.Drawing.Color.Black;
            this.easyChartX.LegendVisible = true;
            easyChartXSeries5.Color = System.Drawing.Color.Red;
            easyChartXSeries5.Marker = SeeSharpTools.JY.GUI.EasyChartXSeries.MarkerType.None;
            easyChartXSeries5.Name = "Series1";
            easyChartXSeries5.Type = SeeSharpTools.JY.GUI.EasyChartXSeries.LineType.FastLine;
            easyChartXSeries5.Visible = true;
            easyChartXSeries5.Width = SeeSharpTools.JY.GUI.EasyChartXSeries.LineWidth.Thin;
            easyChartXSeries5.XPlotAxis = SeeSharpTools.JY.GUI.EasyChartXAxis.PlotAxis.Primary;
            easyChartXSeries5.YPlotAxis = SeeSharpTools.JY.GUI.EasyChartXAxis.PlotAxis.Primary;
            this.easyChartX.LineSeries.Add(easyChartXSeries5);
            this.easyChartX.Location = new System.Drawing.Point(6, 6);
            this.easyChartX.Miscellaneous.CheckInfinity = false;
            this.easyChartX.Miscellaneous.CheckNaN = false;
            this.easyChartX.Miscellaneous.CheckNegtiveOrZero = false;
            this.easyChartX.Miscellaneous.DataStorage = SeeSharpTools.JY.GUI.DataStorageType.Clone;
            this.easyChartX.Miscellaneous.DirectionChartCount = 3;
            this.easyChartX.Miscellaneous.Fitting = SeeSharpTools.JY.GUI.EasyChartX.FitType.Range;
            this.easyChartX.Miscellaneous.MarkerSize = 7;
            this.easyChartX.Miscellaneous.MaxSeriesCount = 32;
            this.easyChartX.Miscellaneous.MaxSeriesPointCount = 4000;
            this.easyChartX.Miscellaneous.ShowFunctionMenu = true;
            this.easyChartX.Miscellaneous.SplitLayoutColumnInterval = 0F;
            this.easyChartX.Miscellaneous.SplitLayoutDirection = SeeSharpTools.JY.GUI.EasyChartXUtility.LayoutDirection.LeftToRight;
            this.easyChartX.Miscellaneous.SplitLayoutRowInterval = 0F;
            this.easyChartX.Miscellaneous.SplitViewAutoLayout = true;
            this.easyChartX.Name = "easyChartX";
            this.easyChartX.SeriesCount = 0;
            this.easyChartX.Size = new System.Drawing.Size(768, 475);
            this.easyChartX.SplitView = false;
            this.easyChartX.TabIndex = 2;
            this.easyChartX.XCursor.AutoInterval = true;
            this.easyChartX.XCursor.Color = System.Drawing.Color.DeepSkyBlue;
            this.easyChartX.XCursor.Interval = 0.001D;
            this.easyChartX.XCursor.Mode = SeeSharpTools.JY.GUI.EasyChartXCursor.CursorMode.Zoom;
            this.easyChartX.XCursor.SelectionColor = System.Drawing.Color.LightGray;
            this.easyChartX.XCursor.Value = double.NaN;
            this.easyChartX.YCursor.AutoInterval = true;
            this.easyChartX.YCursor.Color = System.Drawing.Color.DeepSkyBlue;
            this.easyChartX.YCursor.Interval = 0.001D;
            this.easyChartX.YCursor.Mode = SeeSharpTools.JY.GUI.EasyChartXCursor.CursorMode.Disabled;
            this.easyChartX.YCursor.SelectionColor = System.Drawing.Color.LightGray;
            this.easyChartX.YCursor.Value = double.NaN;
            // 
            // aiTimer
            // 
            this.aiTimer.Interval = 50;
            this.aiTimer.Tick += new System.EventHandler(this.aiTimer_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1084, 561);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.mainTabControl);
            this.Controls.Add(this.titleLabel);
            this.Name = "MainForm";
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.mainTabControl.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabControl2_1.ResumeLayout(false);
            this.tabPage2_1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.tabPage2_2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.tabPage2_3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.Label knobControlValueLabel;
        private System.Windows.Forms.Label knobLabel;
        private System.Windows.Forms.Button openFolderDlgButton;
        private System.Windows.Forms.TextBox pathTextBox;
        private System.Windows.Forms.Button quitButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private SeeSharpTools.JY.GUI.KnobControl knobControl;
        private System.Windows.Forms.Label expSelectionLabel;
        private System.Windows.Forms.ComboBox expComboBox;
        private System.Windows.Forms.TabControl mainTabControl;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabControl tabControl2_1;
        private System.Windows.Forms.TabPage tabPage2_1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.TabPage tabPage2_2;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.TabPage tabPage2_3;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.TabPage tabPage3;
        private SeeSharpTools.JY.GUI.EasyChartX easyChartX;
        private System.Windows.Forms.ComboBox selectedDDSComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.CheckedListBox aiChnCheckedListBox;
        private System.Windows.Forms.Timer aiTimer;
    }
}

