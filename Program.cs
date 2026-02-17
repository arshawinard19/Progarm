using System;
using System.Windows.Forms;

namespace program // << ต้องใช้ชื่อ program
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ถ้าตรงนี้ขีดเส้นแดง แสดงว่า Form1.cs ยังไม่ได้แก้ namespace
            Application.Run(new Form1());
        }
    }
}