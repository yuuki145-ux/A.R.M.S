using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace clinicfinals
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Kill any previous running instance of this program
            string processName = Process.GetCurrentProcess().ProcessName;
            var running = Process.GetProcessesByName(processName)
                                 .Where(p => p.Id != Process.GetCurrentProcess().Id);

            foreach (var p in running)
            {
                try { p.Kill(); } catch { }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start the Login form
            Application.Run(new NurseList());
        }
    }
}
