using System.Runtime.InteropServices;

namespace Gate_Demo
{
    /// <summary>
    /// 门通道参数
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct GateWorkParam
    {
        private byte _Mode;
        private byte _GPI1;
        private byte _GPI2;
        private byte _GPOPower;
        private byte _GPOReading;
        private byte _EASMode;
        private byte _EASGPO;

        public byte Mode
        {
            get { return _Mode; }
            set { _Mode = value; }
        }
        public byte GPI1
        {
            get { return _GPI1; }
            set { _GPI1 = value; }
        }
        public byte GPI2
        {
            get { return _GPI2; }
            set { _GPI2 = value; }
        }
        public byte GPOPower
        {
            get { return _GPOPower; }
            set { _GPOPower = value; }
        }
        public byte GPOReading
        {
            get { return _GPOReading; }
            set { _GPOReading = value; }
        }
        public byte EASMode
        {
            get { return _EASMode; }
            set { _EASMode = value; }
        }
        public byte EASGPO
        {
            get { return _EASGPO; }
            set { _EASGPO = value; }
        }
    }
}
