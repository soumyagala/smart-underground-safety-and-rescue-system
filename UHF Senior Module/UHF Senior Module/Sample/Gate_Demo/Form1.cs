using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gate_Demo
{
    public partial class Form1 : Form
    {
        SocketServer _server = null;
        Reader _reader = null;
        bool IsMonitor = false;

        public Form1()
        {
            InitializeComponent();

            Control.CheckForIllegalCrossThreadCalls = false;//取消线程间的安全检查

            btn_Refresh_Click(null, null);
            cmb_Baud.SelectedIndex = 4;
        }

        private void rb_Port_CheckedChanged(object sender, EventArgs e)
        {
            gb_Port.Enabled = rb_Port.Checked;
        }

        private void rb_COM_CheckedChanged(object sender, EventArgs e)
        {
            gb_COM.Enabled = rb_COM.Checked;
        }

        private void btn_Operate_Click(object sender, EventArgs e)
        {
            if (btn_Operate.Text == "START")
            {
                OnStart();
            }
            else
            {
                OnStop();
            }
        }

        private void OnStart()
        {
            if (rb_COM.Checked)
            {
                try
                {
                    if (_reader != null)
                    {
                        txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + "The reader is already open, please close the reader first!\r\n");
                        return;
                    }
                    if (string.IsNullOrEmpty(cmb_Port.Text))
                    {
                        txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + "Please select a serial port!\r\n");
                        return;
                    }
                    _reader = new Reader();
                    _reader.Open(cmb_Port.Text, (byte)cmb_Baud.SelectedIndex);
                    IsMonitor = true;
                    Task.Run(async () =>
                    {
                        while (true)
                        {
                            await Task.Delay(1000);
                            if (IsMonitor)
                            {
                                try
                                {
                                    if (_reader == null) return;
                                    GateItem gate = _reader.GetGateParam(1000);
                                    if (gate != null)
                                    {
                                        if (gate.DIR == 0x10)
                                        {
                                            txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitor Inbound Data!\r\n");
                                            while (true)
                                            {
                                                TagItem item = _reader.GetTagUii(1000);
                                                if (item == null) return;
                                                txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitoring Data[{item.Code.HexArrayToString()}]\r\n");
                                            }
                                        }
                                        else if (gate.DIR == 0x20)
                                        {
                                            txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitor Outbound Data!\r\n");
                                            while (true)
                                            {
                                                TagItem item = _reader.GetTagUii(1000);
                                                if (item == null) return;
                                                txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitoring Data[{item.Code.HexArrayToString()}]\r\n");
                                            }
                                        }
                                        else
                                            txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Unknown Data[0]!\r\n");
                                    }
                                }
                                catch (Exception ex) { }
                            }
                        }
                    });
                    gb_listening.Enabled = gb_Port.Enabled = gb_COM.Enabled = false;
                    gb_Setting.Enabled = true;
                    InitGateParam();
                    btn_Operate.Text = "STOP";
                    lbl_Message.Text = "If you cannot listen to data, please ensure the Communication Interface is [RS232]";
                }
                catch (Exception ex)
                {
                    _reader = null;
                    lbl_Message.Text = "";
                    txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
                }
            }
            else
            {
                try
                {
                    if (_server != null)
                    {
                        txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + "Do not repeat listening!\r\n");
                        return;
                    }
                    if (string.IsNullOrEmpty(txt_Port.Text))
                    {
                        txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + "Please select listening port!\r\n");
                        return;
                    }
                    int port = Convert.ToInt32(txt_Port.Text);
                    _server = new SocketServer(this, port);
                    _server.StartListen();
                    gb_listening.Enabled = gb_Port.Enabled = gb_COM.Enabled = false;
                    btn_Operate.Text = "STOP";
                    lbl_Message.Text = "If you cannot listen to data, please ensure the Communication Interface is [RJ45]";
                }
                catch (Exception ex)
                {
                    _server = null;
                    lbl_Message.Text = "";
                    txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
                }
            }
        }

        private void OnStop()
        {
            if (rb_COM.Checked)
            {
                try
                {
                    IsMonitor = false;
                    if (_reader != null)
                        _reader.Close();
                    gb_listening.Enabled = gb_COM.Enabled = true;
                    btn_Operate.Text = "START";
                    _reader = null;
                    lbl_Message.Text = "";
                    gb_Setting.Enabled = false;
                    txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + "Stop success!\r\n");
                }
                catch (Exception ex)
                {
                    txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
                }
            }
            else
            {
                try
                {
                    if (_server != null)
                        _server.StopListen();
                    gb_listening.Enabled = gb_Port.Enabled = true;
                    btn_Operate.Text = "START";
                    _server = null;
                    lbl_Message.Text = "";
                    txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + "Stop success!\r\n");
                }
                catch (Exception ex)
                {
                    txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
                }
            }
        }

        private void txt_Port_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '\b')//这是允许输入退格键
            {
                if ((e.KeyChar < '0') || (e.KeyChar > '9'))//这是允许输入0-9数字
                {
                    e.Handled = true;
                }
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            cmb_Port.Items.Clear();
            cmb_Port.Items.AddRange(SerialPort.GetPortNames());
        }

        DeviceParam _device;
        GateWorkParam _gate;
        EASMaskParam _eas;
        private void InitGateParam()
        {
            try
            {
                IsMonitor = false;
                Thread.Sleep(50);
                _device = _reader.GetDevicePara();
                if (_device.port == 0x20) cmb_CommunicationInterface.SelectedIndex = 0;
                else cmb_CommunicationInterface.SelectedIndex = 1;

                _gate = _reader.GetGateWorkParam();
                cmb_Mode.SelectedIndex = _gate.Mode;

                if ((_gate.GPI1 & 0x01) == 0x01) cmb_InGPI.SelectedIndex = 0;
                if ((_gate.GPI1 & 0x02) == 0x02) cmb_InGPI.SelectedIndex = 1;
                if ((_gate.GPI1 & 0x04) == 0x04) cmb_InGPI.SelectedIndex = 2;
                if ((_gate.GPI1 & 0x08) == 0x08) cmb_InGPI.SelectedIndex = 3;
                if ((_gate.GPI1 & 0x10) == 0x10) cmb_InGPI.SelectedIndex = 4;
                if ((_gate.GPI1 & 0x20) == 0x20) cmb_InGPI.SelectedIndex = 5;
                if ((_gate.GPI1 & 0x40) == 0x40) cmb_InGPI.SelectedIndex = 6;
                if ((_gate.GPI1 & 0x80) == 0x80) cmb_InGPI.SelectedIndex = 7;

                if ((_gate.GPI2 & 0x01) == 0x01) cmb_OutGPI.SelectedIndex = 0;
                if ((_gate.GPI2 & 0x02) == 0x02) cmb_OutGPI.SelectedIndex = 1;
                if ((_gate.GPI2 & 0x04) == 0x04) cmb_OutGPI.SelectedIndex = 2;
                if ((_gate.GPI2 & 0x08) == 0x08) cmb_OutGPI.SelectedIndex = 3;
                if ((_gate.GPI2 & 0x10) == 0x10) cmb_OutGPI.SelectedIndex = 4;
                if ((_gate.GPI2 & 0x20) == 0x20) cmb_OutGPI.SelectedIndex = 5;
                if ((_gate.GPI2 & 0x40) == 0x40) cmb_OutGPI.SelectedIndex = 6;
                if ((_gate.GPI2 & 0x80) == 0x80) cmb_OutGPI.SelectedIndex = 7;

                if ((_gate.GPOPower & 0x01) == 0x01) cmb_PowerGPO.SelectedIndex = 0;
                if ((_gate.GPOPower & 0x02) == 0x02) cmb_PowerGPO.SelectedIndex = 1;
                if ((_gate.GPOPower & 0x04) == 0x04) cmb_PowerGPO.SelectedIndex = 2;
                if ((_gate.GPOPower & 0x08) == 0x08) cmb_PowerGPO.SelectedIndex = 3;
                if ((_gate.GPOPower & 0x10) == 0x10) cmb_PowerGPO.SelectedIndex = 4;
                if ((_gate.GPOPower & 0x20) == 0x20) cmb_PowerGPO.SelectedIndex = 5;
                if ((_gate.GPOPower & 0x40) == 0x40) cmb_PowerGPO.SelectedIndex = 6;
                if ((_gate.GPOPower & 0x80) == 0x80) cmb_PowerGPO.SelectedIndex = 7;

                if ((_gate.GPOReading & 0x01) == 0x01) cmb_ReadGPO.SelectedIndex = 0;
                if ((_gate.GPOReading & 0x02) == 0x02) cmb_ReadGPO.SelectedIndex = 1;
                if ((_gate.GPOReading & 0x04) == 0x04) cmb_ReadGPO.SelectedIndex = 2;
                if ((_gate.GPOReading & 0x08) == 0x08) cmb_ReadGPO.SelectedIndex = 3;
                if ((_gate.GPOReading & 0x10) == 0x10) cmb_ReadGPO.SelectedIndex = 4;
                if ((_gate.GPOReading & 0x20) == 0x20) cmb_ReadGPO.SelectedIndex = 5;
                if ((_gate.GPOReading & 0x40) == 0x40) cmb_ReadGPO.SelectedIndex = 6;
                if ((_gate.GPOReading & 0x80) == 0x80) cmb_ReadGPO.SelectedIndex = 7;

                if ((_gate.EASGPO & 0x01) == 0x01) cmb_EASGPO.SelectedIndex = 0;
                if ((_gate.EASGPO & 0x02) == 0x02) cmb_EASGPO.SelectedIndex = 1;
                if ((_gate.EASGPO & 0x04) == 0x04) cmb_EASGPO.SelectedIndex = 2;
                if ((_gate.EASGPO & 0x08) == 0x08) cmb_EASGPO.SelectedIndex = 3;
                if ((_gate.EASGPO & 0x10) == 0x10) cmb_EASGPO.SelectedIndex = 4;
                if ((_gate.EASGPO & 0x20) == 0x20) cmb_EASGPO.SelectedIndex = 5;
                if ((_gate.EASGPO & 0x40) == 0x40) cmb_EASGPO.SelectedIndex = 6;
                if ((_gate.EASGPO & 0x80) == 0x80) cmb_EASGPO.SelectedIndex = 7;

                if ((_gate.EASMode & 0x10) == 0x10) cmb_MatchedData1.SelectedIndex = 1;
                else cmb_MatchedData1.SelectedIndex = 0;
                if ((_gate.EASMode & 0x01) == 0x01) cmb_MatchedData2.SelectedIndex = 1;
                else cmb_MatchedData2.SelectedIndex = 0;

                if (cmb_MatchedData1.SelectedIndex == 0)
                {
                    _eas = _reader.GetEASMask();

                    txt_BeginAddr.Text = ((int)_eas.Addr).ToString();
                    txt_DataLen.Text = ((int)_eas.Len).ToString();
                    txt_MatchedData.Text = _eas.Data.HexArrayToString();
                }
                txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Successfully Getting Parameters!\r\n");
                IsMonitor = true;
            }
            catch (Exception ex)
            {
                IsMonitor = true;
                txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
            }
        }

        private void btn_Get_Click(object sender, EventArgs e)
        {
            if (_reader != null) InitGateParam();
        }

        private void btn_Set_Click(object sender, EventArgs e)
        {
            try
            {
                IsMonitor = false;
                Thread.Sleep(50);
                if (cmb_CommunicationInterface.SelectedIndex == 0) _device.port = 0x20;
                else _device.port = 0x80;
                _reader.SetDevicePara(_device);

                _gate.Mode = (byte)cmb_Mode.SelectedIndex;

                if (cmb_InGPI.SelectedIndex == 0) _gate.GPI1 = 0x01;
                if (cmb_InGPI.SelectedIndex == 1) _gate.GPI1 = 0x02;
                if (cmb_InGPI.SelectedIndex == 2) _gate.GPI1 = 0x04;
                if (cmb_InGPI.SelectedIndex == 3) _gate.GPI1 = 0x08;
                if (cmb_InGPI.SelectedIndex == 4) _gate.GPI1 = 0x10;
                if (cmb_InGPI.SelectedIndex == 5) _gate.GPI1 = 0x20;
                if (cmb_InGPI.SelectedIndex == 6) _gate.GPI1 = 0x40;
                if (cmb_InGPI.SelectedIndex == 7) _gate.GPI1 = 0x80;

                if (cmb_OutGPI.SelectedIndex == 0) _gate.GPI2 = 0x01;
                if (cmb_OutGPI.SelectedIndex == 1) _gate.GPI2 = 0x02;
                if (cmb_OutGPI.SelectedIndex == 2) _gate.GPI2 = 0x04;
                if (cmb_OutGPI.SelectedIndex == 3) _gate.GPI2 = 0x08;
                if (cmb_OutGPI.SelectedIndex == 4) _gate.GPI2 = 0x10;
                if (cmb_OutGPI.SelectedIndex == 5) _gate.GPI2 = 0x20;
                if (cmb_OutGPI.SelectedIndex == 6) _gate.GPI2 = 0x40;
                if (cmb_OutGPI.SelectedIndex == 7) _gate.GPI2 = 0x80;

                if (cmb_PowerGPO.SelectedIndex == 0) _gate.GPOPower = 0x01;
                if (cmb_PowerGPO.SelectedIndex == 1) _gate.GPOPower = 0x02;
                if (cmb_PowerGPO.SelectedIndex == 2) _gate.GPOPower = 0x04;
                if (cmb_PowerGPO.SelectedIndex == 3) _gate.GPOPower = 0x08;
                if (cmb_PowerGPO.SelectedIndex == 4) _gate.GPOPower = 0x10;
                if (cmb_PowerGPO.SelectedIndex == 5) _gate.GPOPower = 0x20;
                if (cmb_PowerGPO.SelectedIndex == 6) _gate.GPOPower = 0x40;
                if (cmb_PowerGPO.SelectedIndex == 7) _gate.GPOPower = 0x80;

                if (cmb_ReadGPO.SelectedIndex == 0) _gate.GPOReading = 0x01;
                if (cmb_ReadGPO.SelectedIndex == 1) _gate.GPOReading = 0x02;
                if (cmb_ReadGPO.SelectedIndex == 2) _gate.GPOReading = 0x04;
                if (cmb_ReadGPO.SelectedIndex == 3) _gate.GPOReading = 0x08;
                if (cmb_ReadGPO.SelectedIndex == 4) _gate.GPOReading = 0x10;
                if (cmb_ReadGPO.SelectedIndex == 5) _gate.GPOReading = 0x20;
                if (cmb_ReadGPO.SelectedIndex == 6) _gate.GPOReading = 0x40;
                if (cmb_ReadGPO.SelectedIndex == 7) _gate.GPOReading = 0x80;

                if (cmb_EASGPO.SelectedIndex == 0) _gate.EASGPO = 0x01;
                if (cmb_EASGPO.SelectedIndex == 1) _gate.EASGPO = 0x02;
                if (cmb_EASGPO.SelectedIndex == 2) _gate.EASGPO = 0x04;
                if (cmb_EASGPO.SelectedIndex == 3) _gate.EASGPO = 0x08;
                if (cmb_EASGPO.SelectedIndex == 4) _gate.EASGPO = 0x10;
                if (cmb_EASGPO.SelectedIndex == 5) _gate.EASGPO = 0x20;
                if (cmb_EASGPO.SelectedIndex == 6) _gate.EASGPO = 0x40;
                if (cmb_EASGPO.SelectedIndex == 7) _gate.EASGPO = 0x80;

                if (cmb_MatchedData1.SelectedIndex == 1) _gate.EASMode |= 0x10;
                else _gate.EASMode &= 0xEF;
                if (cmb_MatchedData2.SelectedIndex == 1) _gate.EASMode |= 0x01;
                else _gate.EASMode &= 0xFE;

                _reader.SetGateWorkParam(_gate);

                if (cmb_MatchedData1.SelectedIndex == 0)
                {
                    _eas.Addr = (byte)Convert.ToInt32(txt_BeginAddr.Text);
                    _eas.Len = (byte)Convert.ToInt32(txt_DataLen.Text);
                    _eas.Data = txt_MatchedData.Text.Replace(" ", "").PadRight(64, '0').HexArrayFromString();

                    _reader.SetEASMask(_eas);
                }
                txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Successfully Setting Parameters!\r\n");
                IsMonitor = true;
            }
            catch (Exception ex)
            {
                IsMonitor = true;
                txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
            }
        }

        // 当前是否正在处理十进制格式化输入
        bool _changeText = false;
        private static readonly char[] s_arrSplit = new char[] { ' ', '\t' };
        private void txt_MatchedData_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (_changeText) return;
                TextBox txb = sender as TextBox;
                if (txb == null) return;
                _changeText = true;
                string text = txb.Text;
                bool needFormat = false;
                for (int i = 0, l = 0; i < text.Length; i++)
                {
                    int j = 0;
                    for (; j < s_arrSplit.Length && s_arrSplit[j] != text[i]; j++) ;
                    if (j >= s_arrSplit.Length)
                    {
                        l++;
                        if (l > 2)
                        {
                            needFormat = true;
                            break;
                        }
                    }
                    else
                        l = 0;
                }
                if (needFormat)
                {
                    if (txb.SelectionLength > 0)
                    {
                        int pos = int.MaxValue;
                        text = text.FormatHexString(ref pos);
                        txb.Text = text;
                        txb.SelectionStart = text.Length;
                        txb.SelectionLength = 0;
                    }
                    else
                    {
                        int pos = txb.SelectionStart;
                        txb.Text = text.FormatHexString(ref pos);
                        txb.SelectionStart = pos;
                        txb.SelectionLength = 0;
                    }
                }
                _changeText = false;
            }
            catch (Exception ex)
            {
                txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
            }
        }

        private void cmb_MatchedData1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_BeginAddr.Enabled = txt_DataLen.Enabled = txt_MatchedData.Enabled = cmb_MatchedData1.Text == "Specific Data Matching";
        }

        private void cmb_Mode_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmb_EASGPO.Enabled = gb_EAS.Enabled = cmb_Mode.Text == "EAS Mode";
        }
    }
}
