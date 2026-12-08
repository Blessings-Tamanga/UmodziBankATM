
using System;
using System.Windows.Forms;

namespace UmodziBankATM48
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form window = new Form();
            window.Text = "Umodzi Bank ATM - Framework 4.8";
            window.Width = 800;
            window.Height = 500;

            Application.Run(window);
        }
    }
}
