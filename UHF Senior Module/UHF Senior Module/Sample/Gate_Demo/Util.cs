using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Gate_Demo
{
    public static class Util
    {
        /// <summary>  
        /// 由byte数组转换为结构体  
        /// </summary>  
        public static T ByteToStructure<T>(this byte[] dataBuffer)
        {
            object structure = null;
            int size = Marshal.SizeOf(typeof(T));
            IntPtr allocIntPtr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.Copy(dataBuffer, 0, allocIntPtr, size);
                structure = Marshal.PtrToStructure(allocIntPtr, typeof(T));
            }
            finally
            {
                Marshal.FreeHGlobal(allocIntPtr);
            }
            return (T)structure;
        }

        public static string HexArrayToString(this byte[] arrData)
        {
            return HexArrayToString(arrData, 0, arrData.Length);
        }

        public static string HexArrayToString(this byte[] arrData, int index, int len)
        {
            if (len == 0)
                return string.Empty;
            if (len == 1)
                return arrData[0].ToString("X2");
            StringBuilder sb = new StringBuilder(len * 3);
            if (arrData.Length > 0)
            {
                len = index + len - 1;
                for (int i = index; i < len; ++i)
                {
                    sb.Append(arrData[i].ToString("X2"));
                    sb.Append(' ');
                }
                sb.Append(arrData[len].ToString("X2"));
            }
            return sb.ToString();
        }

        public static readonly byte[] EmptyArray = new byte[0];
        public static byte[] HexArrayFromString(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return EmptyArray;

            List<byte> lstHex = new List<byte>(1024);
            HexArrayFromString(value, lstHex);
            return lstHex.ToArray();
        }

        private static bool IsHex(char ch)
        {
            return (ch >= '0' && ch <= '9') || (ch >= 'A' && ch <= 'F') || (ch >= 'a' && ch <= 'f');
        }

        private static bool IsSpec(char ch)
        {
            return (ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n');
        }

        private static byte Char2Hex(char ch)
        {
            byte btHex = 0;
            if (ch >= '0' && ch <= '9')
            {
                btHex = (byte)(ch - '0');
            }
            else if (ch >= 'A' && ch <= 'Z')
            {
                btHex = (byte)(ch - 'A' + 10);
            }
            else if (ch >= 'a' && ch <= 'z')
            {
                btHex = (byte)(ch - 'a' + 10);
            }
            return btHex;
        }

        private static void HexArrayFromString(string value, List<byte> lstHex)
        {
            // 当前状态
            // ，0 表示当前字节还没数据，等待接收第一个4位数据
            // ，1 表示已经接收第一个4位数据，等待接收第二个4位数据
            int iState = 0;
            byte btCur = 0, btTmp = 0;
            foreach (char ch in value)
            {
                switch (iState)
                {
                    case 0:
                        if (IsSpec(ch))
                        {
                            continue;
                        }
                        if (!IsHex(ch))
                        {
                            throw new FormatException("错误的十六进制字符串'" + value + "'");
                        }
                        btCur = Char2Hex(ch);
                        iState = 1;
                        break;
                    case 1:
                        if (IsSpec(ch))
                        {
                            lstHex.Add(btCur);
                            iState = 0;
                            continue;
                        }
                        if (!IsHex(ch))
                        {
                            throw new FormatException("错误的十六进制字符串'" + value + "'");
                        }
                        btTmp = Char2Hex(ch);
                        btCur = (byte)((btCur << 4) + btTmp);
                        lstHex.Add(btCur);
                        iState = 0;
                        break;
                    default:
                        throw new FormatException("错误的十六进制字符串'" + value + "'");
                }
            }
            if (iState == 1)
            {
                lstHex.Add(btCur);
            }
        }

        public static string FormatHexString(this string value, ref int pos)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            StringBuilder sb = new StringBuilder();
            int pos2 = pos;
            byte btCur = 0;
            int i = 0;
            int l = 0;
            int k = 0;
            for (; i < value.Length; i++)
            {
                char ch = value[i];
                if (IsSpec(ch))
                {
                    if (l == 0)
                    {
                        k = i + 1;
                        continue;
                    }
                }
                else
                {
                    l++;
                    if (l < 3)
                        continue;
                }

                if (l == 1)
                {
                    btCur = Char2Hex(value[k]);
                    sb.Append(btCur.ToString("X"));
                    sb.Append(' ');

                    if (i >= pos2)
                    {
                        pos = sb.Length - 1;
                        pos2 = int.MaxValue;
                    }
                }
                else if (l == 2)
                {
                    btCur = Char2Hex(value[k]);
                    btCur = (byte)((btCur << 4) + Char2Hex(value[k + 1]));
                    sb.Append(btCur.ToString("X2"));
                    sb.Append(' ');

                    if (i >= pos2)
                    {
                        pos = sb.Length - 1;
                        pos2 = int.MaxValue;
                    }
                }
                else
                {
                    if (i == pos2 + 1)
                    {
                        btCur = Char2Hex(value[k]);
                        sb.Append(btCur.ToString("X"));
                        sb.Append(' ');
                        btCur = Char2Hex(value[k + 1]);
                        btCur = (byte)((btCur << 4) + Char2Hex(value[k + 2]));
                        sb.Append(btCur.ToString("X2"));
                        sb.Append(' ');

                        pos = sb.Length - 4;
                        pos2 = int.MaxValue;
                    }
                    else if (i == pos2)
                    {
                        btCur = Char2Hex(value[k]);
                        btCur = (byte)((btCur << 4) + Char2Hex(value[k + 1]));
                        sb.Append(btCur.ToString("X2"));
                        sb.Append(' ');
                        btCur = Char2Hex(value[k + 2]);
                        sb.Append(btCur.ToString("X"));
                        sb.Append(' ');

                        pos = sb.Length - 2;
                        pos2 = int.MaxValue;
                    }
                    else if (i + 1 == pos2)
                    {
                        btCur = Char2Hex(value[k]);
                        btCur = (byte)((btCur << 4) + Char2Hex(value[k + 1]));
                        sb.Append(btCur.ToString("X2"));
                        sb.Append(' ');
                        btCur = Char2Hex(value[k + 2]);
                        sb.Append(btCur.ToString("X"));
                        sb.Append(' ');

                        pos = sb.Length - 1;
                        pos2 = int.MaxValue;
                    }
                    else
                    {
                        btCur = Char2Hex(value[k]);
                        btCur = (byte)((btCur << 4) + Char2Hex(value[k + 1]));
                        sb.Append(btCur.ToString("X2"));
                        sb.Append(' ');
                        i--;
                    }
                }
                l = 0;
                k = i + 1;
            }
            if (l > 0)
            {
                if (l == 1)
                {
                    btCur = Char2Hex(value[k]);
                    sb.Append(btCur.ToString("X"));
                    sb.Append(' ');

                    if (i >= pos2)
                    {
                        pos = sb.Length - 1;
                        pos2 = int.MaxValue;
                    }
                }
                else if (l == 2)
                {
                    btCur = Char2Hex(value[k]);
                    btCur = (byte)((btCur << 4) + Char2Hex(value[k + 1]));
                    sb.Append(btCur.ToString("X2"));
                    sb.Append(' ');

                    if (i >= pos2)
                    {
                        pos = sb.Length - 1;
                        pos2 = int.MaxValue;
                    }
                }
            }
            else if (sb.Length > 0)
                sb.Length -= 1;
            return sb.ToString();
        }
    }
}
