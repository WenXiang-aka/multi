using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace com.xsw.Keyboard
{
    class Common
    {
        public static GsPyLibRead PY=new GsPyLibRead ();

        public static String getstr;
        public static String outstr;
        public static string[] contensItems;
        /// <summary>
        /// 每页显示最大的数目
        /// </summary>
        public static int maxcount;//每页显示最大的数目
        /// <summary>
        /// 已经显示的词组的下标,从-1开始
        /// </summary>
        public static int CurrentIndex = -1;
        
    }
}
