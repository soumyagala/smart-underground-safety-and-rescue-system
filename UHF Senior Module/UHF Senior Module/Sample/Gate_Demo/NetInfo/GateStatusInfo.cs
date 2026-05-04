using System.Runtime.InteropServices;

namespace Gate_Demo
{
    /// <summary>
    /// 门通道参数
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct GateStatusInfo
    {
        private byte header;
        private byte addr;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        private byte[] cmd;
        private byte len;
        private byte status;
        private byte dir;
        private byte gpi;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        private byte[] systime;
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
        public byte DIR
        {
            get { return dir; }
            set { dir = value; }
        }
        public byte GPI
        {
            get { return gpi; }
            set { gpi = value; }
        }
        public byte[] SYSTIME
        {
            get { return systime; }
            set { systime = value; }
        }
        public byte[] CHECK
        {
            get { return check; }
            set { check = value; }
        }
    }
}
