using System;
using System.Windows.Forms;
using _6551071032_TranMinhHuan_QuanLyThuVien.Forms;

namespace _6551071032_TranMinhHuan_QuanLyThuVien
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
