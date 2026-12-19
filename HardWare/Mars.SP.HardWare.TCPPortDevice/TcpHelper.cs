using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.TCPPortDevice
{
    public class TcpHelper
    {
        public static string hextoascii(string hexStr)
        {

            byte[] buff = new byte[hexStr.Length / 2];
            int index = 0;
            for (int i = 0; i < hexStr.Length; i += 2)
            {
                buff[index] = Convert.ToByte(hexStr.Substring(i, 2), 16);
                ++index;
            }
            return Encoding.Default.GetString(buff);
        }


        public static string asciitohex(string strAscii)
        {
            String strHex = "";
            byte[] ba = System.Text.ASCIIEncoding.Default.GetBytes(strAscii);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in ba)
            {
                sb.Append(b.ToString("x"));
                sb.Append(" ");
            }
            strHex = sb.ToString();
            return strHex;
        }
    }
}
