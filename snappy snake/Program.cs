using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

/// <summary>
/// This program was created by HudenJear for unpaid fundus image scoring work. For questions, contact hudenjear@foxmail.com
/// This program may be used for image annotation for any research purpose.
/// The author is not responsible for any data or property loss caused by misuse or improper operation of this program.
/// 
/// </summary>

namespace FundusScore
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
