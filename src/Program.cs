using System;
using System.Windows.Forms;

namespace CodeSnake {
    static class Program {
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { Application.Run(new GameForm()); }
            catch (Exception ex) { MessageBox.Show(ex.ToString(), "CodeSnake - erro"); }
        }
    }
}
