using System;
using System.Windows.Forms;

namespace Jogo21
{
    internal static class Program
    {
        
        // ponto de entrada principal para o aplicativo
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
