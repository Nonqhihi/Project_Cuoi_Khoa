using System;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV3.GUI;

namespace KhoBachHoaNgocBich_TV3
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
