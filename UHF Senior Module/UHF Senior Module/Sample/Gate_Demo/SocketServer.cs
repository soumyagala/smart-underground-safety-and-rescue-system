using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Gate_Demo
{
    public class SocketServer
    {
        private string _ip = string.Empty;
        private int _port = 0;
        private Socket _socket = null;
        private byte[] buffer = new byte[1024 * 1024 * 2];
        Form1 _owner = null;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="ip">监听的IP</param>
        /// <param name="port">监听的端口</param>
        public SocketServer(Form1 owner, string ip, int port)
        {
            this._owner = owner;
            this._ip = ip;
            this._port = port;
        }

        public SocketServer(Form1 owner, int port)
        {
            this._owner = owner;
            this._ip = "0.0.0.0";
            this._port = port;
        }

        public void StartListen()
        {
            try
            {
                //1.0 实例化套接字(IP4寻找协议,流式协议,TCP协议)
                _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                //2.0 创建IP对象
                IPAddress address = IPAddress.Parse(_ip);
                //3.0 创建网络端口,包括ip和端口
                IPEndPoint endPoint = new IPEndPoint(address, _port);
                //4.0 绑定套接字
                _socket.Bind(endPoint);
                //5.0 设置最大连接数
                _socket.Listen(int.MaxValue);
                _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Successfully listened to message[{_socket.LocalEndPoint.ToString()}]\r\n");
                //6.0 开始监听
                Thread thread = new Thread(ListenClientConnect);
                thread.IsBackground = true;
                thread.Start();
            }
            catch (Exception ex)
            {
                _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
            }
        }

        /// <summary>
        /// 监听客户端连接
        /// </summary>
        private void ListenClientConnect()
        {
            try
            {
                while (true)
                {
                    //Socket创建的新连接
                    Socket clientSocket = _socket.Accept();
                    // clientSocket.Send(Encoding.UTF8.GetBytes("服务端发送消息:"));
                    Thread thread = new Thread(ReceiveMessage);
                    thread.IsBackground = true;
                    thread.Start(clientSocket);
                    _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"[{clientSocket.RemoteEndPoint}]was launched!\r\n");
                }
            }
            catch { }
        }

        /// <summary>
        /// 接收客户端消息
        /// </summary>
        /// <param name="socket">来自客户端的socket</param>
        private void ReceiveMessage(object socket)
        {
            Socket clientSocket = (Socket)socket;
            while (true)
            {
                try
                {
                    //获取从客户端发来的数据
                    int length = clientSocket.Receive(buffer);
                    // 
                    if (length == 14)
                    {
                        GateStatusInfo gate = Util.ByteToStructure<GateStatusInfo>(buffer);
                        if (gate.DIR == 0x10)
                            _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitor Inbound Data!\r\n");
                        else if (gate.DIR == 0x20)
                            _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitor Outbound Data!\r\n");
                        else if (gate.DIR == 0x00)
                            _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitor End!\r\n");
                        else
                            _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Unknown Data[1]!\r\n");
                    }
                    else if (length % 25 == 0)
                    {
                        int count = length / 25;
                        for (int i = 0; i < count; i++)
                        {
                            byte[] bytes = new byte[268];
                            Buffer.BlockCopy(buffer, i * 25, bytes, 0, 23);
                            Buffer.BlockCopy(buffer, i * 25, bytes, 266, 2);
                            TagItemInfo tag = Util.ByteToStructure<TagItemInfo>(bytes);
                            _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Monitoring Data[{tag.CODE.HexArrayToString(0, tag.CODELEN)}]\r\n");
                        }
                    }
                    else
                        _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + $"Unknown Data[0]!\r\n");
                }
                catch (Exception ex)
                {
                    _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
                    clientSocket.Shutdown(SocketShutdown.Both);
                    clientSocket.Close();
                    break;
                }
            }
        }

        public void StopListen()
        {
            try
            {
                _socket.Close();
            }
            catch (Exception ex)
            {
                _owner.txt_Log.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:dd") + " : " + ex.Message + "\r\n");
            }
        }
    }
}
