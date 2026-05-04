using System.Runtime.InteropServices;

namespace Gate_Demo
{
    /// <summary>
    /// 盘点到的标签项
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct TagItemInfo
    {
        private byte header;
        private byte addr;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        private byte[] cmd;
        private byte len;
        private byte status;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        private byte[] rssi;
        private byte ant;
        private byte channel;
        private byte codelen;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
        private byte[] code;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        private byte[] check;

        public byte HEADER
        {
            get { return header; }
            set { header = value; }
        }
        public byte ADDR
        {
            get { return addr; }
            set { addr = value; }
        }
        public byte[] CMD
        {
            get { return cmd; }
            set { cmd = value; }
        }
        public byte LEN
        {
            get { return len; }
            set { len = value; }
        }
        public byte STATUS
        {
            get { return status; }
            set { status = value; }
        }
        public byte[] RSSI
        {
            get { return rssi; }
            set { rssi = value; }
        }
        public byte ANT
        {
            get { return ant; }
            set { ant = value; }
        }
        public byte CHANNEL
        {
            get { return channel; }
            set { channel = value; }
        }
        public byte CODELEN
        {
            get { return codelen; }
            set { codelen = value; }
        }
        public byte[] CODE
        {
            get { return code; }
            set { code = value; }
        }
        public byte[] CHECK
        {
            get { return check; }
            set { check = value; }
        }
    }
}
