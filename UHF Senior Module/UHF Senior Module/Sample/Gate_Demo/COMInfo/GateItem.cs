namespace Gate_Demo
{
    public class GateItem
    {
        private byte dir;
        private byte gpi;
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

        internal GateItem(GateParam param)
        {
            dir = param.DIR;
            gpi = param.GPI;
            systime = param.SYSTIME;
        }
    }
}
