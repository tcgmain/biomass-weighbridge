using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Weighbridge_V._1._0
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
            //Application.Run(new frmHome());
            Application.Run(new Login());
            //LoginInfo.UserID = "2";
            //Application.Run(new frmUser());

        }
    }
}
