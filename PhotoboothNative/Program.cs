using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoboothNative
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. JALANKAN SPLASH SCREEN DULU
            Application.Run(new SplashScreen());

            // 2. SETELAH SPLASH SCREEN DITUTUP, BARU BUKA FORM UTAMA
            Application.Run(new Form1());
        }
    }
}
