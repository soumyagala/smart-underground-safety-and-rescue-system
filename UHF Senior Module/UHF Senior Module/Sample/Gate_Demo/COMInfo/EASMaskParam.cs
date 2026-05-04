using System.Runtime.InteropServices;

namespace Gate_Demo
{
    [StructLayout(LayoutKind.Sequential)]
    public struct EASMaskParam
    {
        /// <summary>
        /// 起始位置
        /// </summary>
        byte addr;
        /// <summary>
        /// 数据长度
        /// </summary>
        byte len;
        /// <summary>
        /// 数据
        /// </summary>
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        byte[] data;

        public byte Addr
        {
            get { return addr; }
            set { addr = value; }
        }

        public byte Len
        {
            get { return len; }
            set { len = value; }
        }

        public byte[] Data
        {
            get { return data; }
            set { data = value; }
        }
    }
}
