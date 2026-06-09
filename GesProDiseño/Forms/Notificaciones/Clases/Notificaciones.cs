using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
namespace GesProDiseño.Forms.Notificaciones.Clases
{
  public  class Notificaciones
    {
        private const int FLASHW_CAPTION = 0x00000001;
        private const int FLASHW_TRAY = 0x00000002;
        private const int FLASHW_ALL = (FLASHW_CAPTION | FLASHW_TRAY);
        private const int FLASHW_STOP = 0;
        private const int FLASHW_TIMER = 0x00000004;
        private const int FLASHW_TIMERNOFG = 0x0000000C;
        [DllImport("user32.dll")]
        public static extern int FlashWindowEx(ref FLASHWINFO pfwi);

        public struct FLASHWINFO
        {

            public int cbSize;
            public IntPtr hwnd;
            public int dwFlags;
            public int uCount;
            public int dwTimeout;
        }

        public Notificaciones()
        {

        }

    }

        
}
