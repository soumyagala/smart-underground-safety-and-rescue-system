namespace Gate_Demo
{
    partial class Form1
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
            this.txt_Log = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gb_Setting = new System.Windows.Forms.GroupBox();
            this.gb_EAS = new System.Windows.Forms.GroupBox();
            this.txt_MatchedData = new System.Windows.Forms.TextBox();
            this.txt_DataLen = new System.Windows.Forms.TextBox();
            this.txt_BeginAddr = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cmb_MatchedData2 = new System.Windows.Forms.ComboBox();
            this.cmb_MatchedData1 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmb_EASGPO = new System.Windows.Forms.ComboBox();
            this.cmb_PowerGPO = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmb_ReadGPO = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmb_OutGPI = new System.Windows.Forms.ComboBox();
            this.btn_Get = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.cmb_InGPI = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_Set = new System.Windows.Forms.Button();
            this.cmb_Mode = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_Operate = new System.Windows.Forms.Button();
            this.gb_COM = new System.Windows.Forms.GroupBox();
            this.cmb_Baud = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.cmb_Port = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gb_Port = new System.Windows.Forms.GroupBox();
            this.txt_Port = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gb_listening = new System.Windows.Forms.GroupBox();
            this.rb_COM = new System.Windows.Forms.RadioButton();
            this.rb_Port = new System.Windows.Forms.RadioButton();
            this.lbl_Message = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmb_CommunicationInterface = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.gb_Setting.SuspendLayout();
            this.gb_EAS.SuspendLayout();
            this.gb_COM.SuspendLayout();
            this.gb_Port.SuspendLayout();
            this.gb_listening.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_Log
            // 
            this.txt_Log.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txt_Log.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_Log.Location = new System.Drawing.Point(205, 0);
            this.txt_Log.Margin = new System.Windows.Forms.Padding(5);
            this.txt_Log.Multiline = true;
            this.txt_Log.Name = "txt_Log";
            this.txt_Log.ReadOnly = true;
            this.txt_Log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Log.Size = new System.Drawing.Size(595, 533);
            this.txt_Log.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.gb_Setting);
            this.panel1.Controls.Add(this.btn_Operate);
            this.panel1.Controls.Add(this.gb_COM);
            this.panel1.Controls.Add(this.gb_Port);
            this.panel1.Controls.Add(this.gb_listening);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(5);
            this.panel1.Size = new System.Drawing.Size(205, 545);
            this.panel1.TabIndex = 2;
            // 
            // gb_Setting
            // 
            this.gb_Setting.Controls.Add(this.groupBox1);
            this.gb_Setting.Controls.Add(this.gb_EAS);
            this.gb_Setting.Controls.Add(this.label9);
            this.gb_Setting.Controls.Add(this.cmb_EASGPO);
            this.gb_Setting.Controls.Add(this.cmb_PowerGPO);
            this.gb_Setting.Controls.Add(this.label7);
            this.gb_Setting.Controls.Add(this.cmb_ReadGPO);
            this.gb_Setting.Controls.Add(this.label8);
            this.gb_Setting.Controls.Add(this.cmb_OutGPI);
            this.gb_Setting.Controls.Add(this.btn_Get);
            this.gb_Setting.Controls.Add(this.label6);
            this.gb_Setting.Controls.Add(this.cmb_InGPI);
            this.gb_Setting.Controls.Add(this.label5);
            this.gb_Setting.Controls.Add(this.btn_Set);
            this.gb_Setting.Controls.Add(this.cmb_Mode);
            this.gb_Setting.Controls.Add(this.label4);
            this.gb_Setting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_Setting.Enabled = false;
            this.gb_Setting.Location = new System.Drawing.Point(5, 180);
            this.gb_Setting.Name = "gb_Setting";
            this.gb_Setting.Size = new System.Drawing.Size(195, 360);
            this.gb_Setting.TabIndex = 4;
            this.gb_Setting.TabStop = false;
            this.gb_Setting.Text = "Setting";
            // 
            // gb_EAS
            // 
            this.gb_EAS.Controls.Add(this.txt_MatchedData);
            this.gb_EAS.Controls.Add(this.txt_DataLen);
            this.gb_EAS.Controls.Add(this.txt_BeginAddr);
            this.gb_EAS.Controls.Add(this.label12);
            this.gb_EAS.Controls.Add(this.label11);
            this.gb_EAS.Controls.Add(this.label10);
            this.gb_EAS.Controls.Add(this.cmb_MatchedData2);
            this.gb_EAS.Controls.Add(this.cmb_MatchedData1);
            this.gb_EAS.Location = new System.Drawing.Point(3, 190);
            this.gb_EAS.Name = "gb_EAS";
            this.gb_EAS.Size = new System.Drawing.Size(185, 142);
            this.gb_EAS.TabIndex = 17;
            this.gb_EAS.TabStop = false;
            this.gb_EAS.Text = "EAS Matched Data";
            // 
            // txt_MatchedData
            // 
            this.txt_MatchedData.Enabled = false;
            this.txt_MatchedData.Location = new System.Drawing.Point(6, 118);
            this.txt_MatchedData.Name = "txt_MatchedData";
            this.txt_MatchedData.Size = new System.Drawing.Size(173, 21);
            this.txt_MatchedData.TabIndex = 23;
            this.txt_MatchedData.TextChanged += new System.EventHandler(this.txt_MatchedData_TextChanged);
            // 
            // txt_DataLen
            // 
            this.txt_DataLen.Enabled = false;
            this.txt_DataLen.Location = new System.Drawing.Point(74, 82);
            this.txt_DataLen.Name = "txt_DataLen";
            this.txt_DataLen.Size = new System.Drawing.Size(105, 21);
            this.txt_DataLen.TabIndex = 22;
            // 
            // txt_BeginAddr
            // 
            this.txt_BeginAddr.Enabled = false;
            this.txt_BeginAddr.Location = new System.Drawing.Point(74, 60);
            this.txt_BeginAddr.Name = "txt_BeginAddr";
            this.txt_BeginAddr.Size = new System.Drawing.Size(105, 21);
            this.txt_BeginAddr.TabIndex = 21;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 106);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(71, 12);
            this.label12.TabIndex = 20;
            this.label12.Text = "MatchedData";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 85);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 12);
            this.label11.TabIndex = 19;
            this.label11.Text = "DataLen";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(9, 63);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 12);
            this.label10.TabIndex = 18;
            this.label10.Text = "BeginAddr";
            // 
            // cmb_MatchedData2
            // 
            this.cmb_MatchedData2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_MatchedData2.FormattingEnabled = true;
            this.cmb_MatchedData2.Items.AddRange(new object[] {
            "Respond when successful",
            "Respond when fails"});
            this.cmb_MatchedData2.Location = new System.Drawing.Point(6, 39);
            this.cmb_MatchedData2.Name = "cmb_MatchedData2";
            this.cmb_MatchedData2.Size = new System.Drawing.Size(173, 20);
            this.cmb_MatchedData2.TabIndex = 17;
            // 
            // cmb_MatchedData1
            // 
            this.cmb_MatchedData1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_MatchedData1.FormattingEnabled = true;
            this.cmb_MatchedData1.Items.AddRange(new object[] {
            "Specific Data Matching",
            "Specific Tag Matching"});
            this.cmb_MatchedData1.Location = new System.Drawing.Point(6, 18);
            this.cmb_MatchedData1.Name = "cmb_MatchedData1";
            this.cmb_MatchedData1.Size = new System.Drawing.Size(173, 20);
            this.cmb_MatchedData1.TabIndex = 16;
            this.cmb_MatchedData1.SelectedIndexChanged += new System.EventHandler(this.cmb_MatchedData1_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 172);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 12);
            this.label9.TabIndex = 16;
            this.label9.Text = "EAS_GPO";
            // 
            // cmb_EASGPO
            // 
            this.cmb_EASGPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_EASGPO.FormattingEnabled = true;
            this.cmb_EASGPO.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cmb_EASGPO.Location = new System.Drawing.Point(77, 169);
            this.cmb_EASGPO.Name = "cmb_EASGPO";
            this.cmb_EASGPO.Size = new System.Drawing.Size(111, 20);
            this.cmb_EASGPO.TabIndex = 15;
            // 
            // cmb_PowerGPO
            // 
            this.cmb_PowerGPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_PowerGPO.FormattingEnabled = true;
            this.cmb_PowerGPO.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cmb_PowerGPO.Location = new System.Drawing.Point(77, 127);
            this.cmb_PowerGPO.Name = "cmb_PowerGPO";
            this.cmb_PowerGPO.Size = new System.Drawing.Size(111, 20);
            this.cmb_PowerGPO.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 151);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 13;
            this.label7.Text = "Read_GPO";
            // 
            // cmb_ReadGPO
            // 
            this.cmb_ReadGPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_ReadGPO.FormattingEnabled = true;
            this.cmb_ReadGPO.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cmb_ReadGPO.Location = new System.Drawing.Point(77, 148);
            this.cmb_ReadGPO.Name = "cmb_ReadGPO";
            this.cmb_ReadGPO.Size = new System.Drawing.Size(111, 20);
            this.cmb_ReadGPO.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 130);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 12);
            this.label8.TabIndex = 11;
            this.label8.Text = "Power_GPO";
            // 
            // cmb_OutGPI
            // 
            this.cmb_OutGPI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_OutGPI.FormattingEnabled = true;
            this.cmb_OutGPI.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cmb_OutGPI.Location = new System.Drawing.Point(77, 106);
            this.cmb_OutGPI.Name = "cmb_OutGPI";
            this.cmb_OutGPI.Size = new System.Drawing.Size(111, 20);
            this.cmb_OutGPI.TabIndex = 10;
            // 
            // btn_Get
            // 
            this.btn_Get.Location = new System.Drawing.Point(6, 334);
            this.btn_Get.Name = "btn_Get";
            this.btn_Get.Size = new System.Drawing.Size(89, 23);
            this.btn_Get.TabIndex = 6;
            this.btn_Get.Text = "Get";
            this.btn_Get.UseVisualStyleBackColor = true;
            this.btn_Get.Click += new System.EventHandler(this.btn_Get_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 109);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 12);
            this.label6.TabIndex = 9;
            this.label6.Text = "Out_GPI";
            // 
            // cmb_InGPI
            // 
            this.cmb_InGPI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_InGPI.FormattingEnabled = true;
            this.cmb_InGPI.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cmb_InGPI.Location = new System.Drawing.Point(77, 85);
            this.cmb_InGPI.Name = "cmb_InGPI";
            this.cmb_InGPI.Size = new System.Drawing.Size(111, 20);
            this.cmb_InGPI.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 88);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 7;
            this.label5.Text = "In_GPI";
            // 
            // btn_Set
            // 
            this.btn_Set.Location = new System.Drawing.Point(101, 334);
            this.btn_Set.Name = "btn_Set";
            this.btn_Set.Size = new System.Drawing.Size(89, 23);
            this.btn_Set.TabIndex = 5;
            this.btn_Set.Text = "Set";
            this.btn_Set.UseVisualStyleBackColor = true;
            this.btn_Set.Click += new System.EventHandler(this.btn_Set_Click);
            // 
            // cmb_Mode
            // 
            this.cmb_Mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Mode.FormattingEnabled = true;
            this.cmb_Mode.Items.AddRange(new object[] {
            "Inventory Mode",
            "EAS Mode"});
            this.cmb_Mode.Location = new System.Drawing.Point(77, 64);
            this.cmb_Mode.Name = "cmb_Mode";
            this.cmb_Mode.Size = new System.Drawing.Size(111, 20);
            this.cmb_Mode.TabIndex = 4;
            this.cmb_Mode.SelectedIndexChanged += new System.EventHandler(this.cmb_Mode_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 67);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "Gate Mode";
            // 
            // btn_Operate
            // 
            this.btn_Operate.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Operate.Location = new System.Drawing.Point(5, 157);
            this.btn_Operate.Name = "btn_Operate";
            this.btn_Operate.Size = new System.Drawing.Size(195, 23);
            this.btn_Operate.TabIndex = 3;
            this.btn_Operate.Text = "START";
            this.btn_Operate.UseVisualStyleBackColor = true;
            this.btn_Operate.Click += new System.EventHandler(this.btn_Operate_Click);
            // 
            // gb_COM
            // 
            this.gb_COM.Controls.Add(this.cmb_Baud);
            this.gb_COM.Controls.Add(this.label3);
            this.gb_COM.Controls.Add(this.btn_Refresh);
            this.gb_COM.Controls.Add(this.cmb_Port);
            this.gb_COM.Controls.Add(this.label2);
            this.gb_COM.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_COM.Enabled = false;
            this.gb_COM.Location = new System.Drawing.Point(5, 95);
            this.gb_COM.Name = "gb_COM";
            this.gb_COM.Size = new System.Drawing.Size(195, 62);
            this.gb_COM.TabIndex = 2;
            this.gb_COM.TabStop = false;
            this.gb_COM.Text = "COM";
            // 
            // cmb_Baud
            // 
            this.cmb_Baud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Baud.FormattingEnabled = true;
            this.cmb_Baud.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.cmb_Baud.Location = new System.Drawing.Point(77, 37);
            this.cmb_Baud.Name = "cmb_Baud";
            this.cmb_Baud.Size = new System.Drawing.Size(111, 20);
            this.cmb_Baud.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "Baud rate";
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Refresh.Location = new System.Drawing.Point(163, 9);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(25, 25);
            this.btn_Refresh.TabIndex = 3;
            this.btn_Refresh.Text = "↺";
            this.btn_Refresh.UseVisualStyleBackColor = true;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // cmb_Port
            // 
            this.cmb_Port.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Port.FormattingEnabled = true;
            this.cmb_Port.Location = new System.Drawing.Point(46, 14);
            this.cmb_Port.Name = "cmb_Port";
            this.cmb_Port.Size = new System.Drawing.Size(111, 20);
            this.cmb_Port.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "Port";
            // 
            // gb_Port
            // 
            this.gb_Port.Controls.Add(this.txt_Port);
            this.gb_Port.Controls.Add(this.label1);
            this.gb_Port.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_Port.Location = new System.Drawing.Point(5, 49);
            this.gb_Port.Name = "gb_Port";
            this.gb_Port.Size = new System.Drawing.Size(195, 46);
            this.gb_Port.TabIndex = 1;
            this.gb_Port.TabStop = false;
            this.gb_Port.Text = "Port";
            // 
            // txt_Port
            // 
            this.txt_Port.Location = new System.Drawing.Point(46, 14);
            this.txt_Port.Name = "txt_Port";
            this.txt_Port.Size = new System.Drawing.Size(142, 21);
            this.txt_Port.TabIndex = 1;
            this.txt_Port.Text = "9527";
            this.txt_Port.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_Port_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Port";
            // 
            // gb_listening
            // 
            this.gb_listening.Controls.Add(this.rb_COM);
            this.gb_listening.Controls.Add(this.rb_Port);
            this.gb_listening.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_listening.Location = new System.Drawing.Point(5, 5);
            this.gb_listening.Name = "gb_listening";
            this.gb_listening.Size = new System.Drawing.Size(195, 44);
            this.gb_listening.TabIndex = 0;
            this.gb_listening.TabStop = false;
            this.gb_listening.Text = "Listening";
            // 
            // rb_COM
            // 
            this.rb_COM.AutoSize = true;
            this.rb_COM.Location = new System.Drawing.Point(133, 20);
            this.rb_COM.Name = "rb_COM";
            this.rb_COM.Size = new System.Drawing.Size(41, 16);
            this.rb_COM.TabIndex = 1;
            this.rb_COM.Text = "COM";
            this.rb_COM.UseVisualStyleBackColor = true;
            this.rb_COM.CheckedChanged += new System.EventHandler(this.rb_COM_CheckedChanged);
            // 
            // rb_Port
            // 
            this.rb_Port.AutoSize = true;
            this.rb_Port.Checked = true;
            this.rb_Port.Location = new System.Drawing.Point(14, 20);
            this.rb_Port.Name = "rb_Port";
            this.rb_Port.Size = new System.Drawing.Size(47, 16);
            this.rb_Port.TabIndex = 0;
            this.rb_Port.TabStop = true;
            this.rb_Port.Text = "Port";
            this.rb_Port.UseVisualStyleBackColor = true;
            this.rb_Port.CheckedChanged += new System.EventHandler(this.rb_Port_CheckedChanged);
            // 
            // lbl_Message
            // 
            this.lbl_Message.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbl_Message.ForeColor = System.Drawing.Color.Red;
            this.lbl_Message.Location = new System.Drawing.Point(205, 533);
            this.lbl_Message.Name = "lbl_Message";
            this.lbl_Message.Size = new System.Drawing.Size(595, 12);
            this.lbl_Message.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmb_CommunicationInterface);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Location = new System.Drawing.Point(3, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(187, 48);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Communication Interface";
            // 
            // cmb_CommunicationInterface
            // 
            this.cmb_CommunicationInterface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_CommunicationInterface.FormattingEnabled = true;
            this.cmb_CommunicationInterface.Items.AddRange(new object[] {
            "RJ45",
            "RS232"});
            this.cmb_CommunicationInterface.Location = new System.Drawing.Point(11, 21);
            this.cmb_CommunicationInterface.Name = "cmb_CommunicationInterface";
            this.cmb_CommunicationInterface.Size = new System.Drawing.Size(174, 20);
            this.cmb_CommunicationInterface.TabIndex = 6;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(9, 24);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(0, 12);
            this.label13.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 545);
            this.Controls.Add(this.txt_Log);
            this.Controls.Add(this.lbl_Message);
            this.Controls.Add(this.panel1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(816, 584);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(816, 584);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gate Reader Demo";
            this.panel1.ResumeLayout(false);
            this.gb_Setting.ResumeLayout(false);
            this.gb_Setting.PerformLayout();
            this.gb_EAS.ResumeLayout(false);
            this.gb_EAS.PerformLayout();
            this.gb_COM.ResumeLayout(false);
            this.gb_COM.PerformLayout();
            this.gb_Port.ResumeLayout(false);
            this.gb_Port.PerformLayout();
            this.gb_listening.ResumeLayout(false);
            this.gb_listening.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox txt_Log;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gb_listening;
        private System.Windows.Forms.RadioButton rb_COM;
        private System.Windows.Forms.RadioButton rb_Port;
        private System.Windows.Forms.Button btn_Operate;
        private System.Windows.Forms.GroupBox gb_COM;
        private System.Windows.Forms.ComboBox cmb_Baud;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.ComboBox cmb_Port;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gb_Port;
        private System.Windows.Forms.TextBox txt_Port;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gb_Setting;
        private System.Windows.Forms.Button btn_Get;
        private System.Windows.Forms.Button btn_Set;
        private System.Windows.Forms.ComboBox cmb_Mode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox gb_EAS;
        private System.Windows.Forms.TextBox txt_MatchedData;
        private System.Windows.Forms.TextBox txt_DataLen;
        private System.Windows.Forms.TextBox txt_BeginAddr;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmb_MatchedData2;
        private System.Windows.Forms.ComboBox cmb_MatchedData1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmb_EASGPO;
        private System.Windows.Forms.ComboBox cmb_PowerGPO;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmb_ReadGPO;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmb_OutGPI;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmb_InGPI;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_Message;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmb_CommunicationInterface;
        private System.Windows.Forms.Label label13;
    }
}

