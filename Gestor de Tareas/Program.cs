using System;
namespace Gestor_de_Tareas
{
    internal static class Program
    {
        // creearemos un gestor de tareas 
        [STAThread]
        static void Main()
        { 
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}