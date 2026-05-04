using System.Runtime.InteropServices;

namespace Gate_Demo
{
    /// <summary>
    /// 门通道参数
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct GateParam
    {
        private byte dir;
        private byte gpi;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        private byte[] systime;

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
    }
}
