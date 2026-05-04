using System;
using System.IO;
using System.Threading;

namespace Gate_Demo
{
    public unsafe partial class Reader
    {
        IntPtr m_handler = IntPtr.Zero;
        volatile int m_iState = 0;

        public void Open(string port, byte Baudrate)
        {
            if (port == null)
                throw new ArgumentNullException("port(Serial)");
            port = port.Trim();
            if (port.Length == 0)
                throw new ArgumentException("please input serial", "port(serial)");
            if (m_iState != 0)
                throw new InvalidOperationException("reader is already opened");

            if (m_handler != IntPtr.Zero)
            {
                try { API.CloseDevice(m_handler); } catch { }
                m_handler = IntPtr.Zero;
            }
            int state = API.OpenDevice(out m_handler, port, Baudrate);
            if (state != ReaderException.ERROR_SUCCESS)
            {
                m_handler = IntPtr.Zero;
                throw new IOException("serial '" + port + "' open fail");
            }
            m_iState = 1;
        }

        public void Close()
        {
            if (m_handler != IntPtr.Zero)
            {
                try { API.CloseDevice(m_handler); }
                catch { }
                m_handler = IntPtr.Zero;
            }
            m_iState = 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ReaderException"></exception>
        public DeviceParam GetDevicePara()
        {
            Thread.Sleep(50);
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");
            DeviceParam info;
            int state = API.GetDevicePara(m_handler, out info);
            if (state == ReaderException.ERROR_SUCCESS)
                return info;
            throw new ReaderException(state);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ReaderException"></exception>
        public void SetDevicePara(DeviceParam info)
        {
            Thread.Sleep(50);
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");
            int state = API.SetDevicePara(m_handler, info);
            if (state == ReaderException.ERROR_SUCCESS)
                return;
            throw new ReaderException(state);
        }

        public void Inventory(byte invCount, uint invParam)
        {
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");

            int state = API.InventoryContinue(m_handler, invCount, invParam);
            if (state == ReaderException.ERROR_SUCCESS)
                return;
            throw new ReaderException(state);
        }

        public void InventoryStop(ushort timeoutMs)
        {
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");

            int state = API.InventoryStop(m_handler, timeoutMs);
            if (state == ReaderException.ERROR_SUCCESS)
                return;
            throw new ReaderException(state);
        }

        public TagItem GetTagUii(ushort timeoutMs)
        {
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");

            TagInfo info;
            int state = API.GetTagUii(m_handler, out info, timeoutMs);
            if (state == ReaderException.ERROR_CMD_NO_TAG)
                return null;
            if (state == ReaderException.ERROR_SUCCESS)
                return new TagItem(info);
            throw new ReaderException(state);
        }

        public GateItem GetGateParam(ushort timeout)
        {
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");
            GateParam gate;
            int state = API.GetGateStatus(m_handler, out gate, timeout);
            if (state == ReaderException.ERROR_SUCCESS)
                return new GateItem(gate);
            throw new ReaderException(state);
        }

        public GateWorkParam GetGateWorkParam()
        {
            Thread.Sleep(50);
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");
            GateWorkParam gate;
            int state = API.GetGateWorkParam(m_handler, out gate);
            if (state == ReaderException.ERROR_SUCCESS)
                return gate;
            throw new ReaderException(state);
        }

        public void SetGateWorkParam(GateWorkParam gate)
        {
            Thread.Sleep(50);
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");
            int state = API.SetGateWorkParam(m_handler, gate);
            if (state == ReaderException.ERROR_SUCCESS)
                return;
            throw new ReaderException(state);
        }

        public EASMaskParam GetEASMask()
        {
            Thread.Sleep(50);
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");
            EASMaskParam eas;
            int state = API.GetEASMask(m_handler, out eas);
            if (state == ReaderException.ERROR_SUCCESS)
                return eas;
            throw new ReaderException(state);
        }

        public void SetEASMask(EASMaskParam eas)
        {
            Thread.Sleep(50);
            if (m_iState == 0)
                throw new InvalidOperationException("Reader is not open");
            int state = API.SetEASMask(m_handler, eas);
            if (state == ReaderException.ERROR_SUCCESS)
                return;
            throw new ReaderException(state);
        }

        static readonly ushort PRESET_VALUE = 0xFFFF;
        static readonly ushort POLYNOMIAL = 0x8408;

        public unsafe ushort Crc16Cal(byte[] pucY, ushort ucX, ushort CrcValue)
        {
            ushort ucI, ucJ;
            ushort uiCrcValue;
            if (CrcValue == 0xFFFF)    // first value
            {
                uiCrcValue = PRESET_VALUE;
            }
            else
            {
                uiCrcValue = CrcValue;
            }
            for (ucI = 1; ucI < ucX; ucI++)
            {
                uiCrcValue = (ushort)(uiCrcValue ^ pucY[ucI]);
                for (ucJ = 0; ucJ < 8; ucJ++)
                {
                    if ((uiCrcValue & 0x0001) != 0)
                    {
                        uiCrcValue = (ushort)((uiCrcValue >> 1) ^ POLYNOMIAL);
                    }
                    else
                    {
                        uiCrcValue = (ushort)(uiCrcValue >> 1);
                    }
                }
            }
            return uiCrcValue;
        }
    }
}
