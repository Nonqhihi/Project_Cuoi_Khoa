using System;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV2.GUI;

namespace KhoBachHoaNgocBich_TV2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmMain());
        }
    }
}
