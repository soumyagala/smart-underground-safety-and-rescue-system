using System;
using System.Runtime.InteropServices;

namespace Gate_Demo
{
    public unsafe class API
    {
        [DllImport("UHFPrimeReader.dll", CharSet = CharSet.Ansi,CallingConvention = CallingConvention.Cdecl)]
        public static extern int OpenDevice(out IntPtr m_hPort, string strComPort, byte Baudrate);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CloseDevice(IntPtr hComm);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetDevicePara(IntPtr hComm, out DeviceParam devInfo);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetDevicePara(IntPtr hComm, DeviceParam devInfo);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int InventoryContinue(IntPtr hComm, byte invCount, uint invParam);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetTagUii(IntPtr hComm, out TagInfo tag_info, ushort timeout);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int InventoryStop(IntPtr hComm, ushort timeout);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetGateStatus(IntPtr handler, out GateParam gpioInfo, ushort timeout);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetGateWorkParam(IntPtr handler, out GateWorkParam gpioInfo);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetGateWorkParam(IntPtr handler, GateWorkParam gpioInfo);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetEASMask(IntPtr handler, out EASMaskParam easInfo);
        [DllImport("UHFPrimeReader.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SetEASMask(IntPtr handler, EASMaskParam easInfo);
    }
}
