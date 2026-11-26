using System;
using System.Windows.Forms;
using BankAtmMdiSystem.GUI;

namespace BankAtmMdiSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmBankAtmMain());
        }
    }
}
