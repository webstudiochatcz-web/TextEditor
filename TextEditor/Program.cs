using System;
using System.Windows.Forms;

namespace TextEditor
{
    // Главный класс программы
    static class Program
    {
        // Точка входа в приложение
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}