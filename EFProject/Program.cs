using EFProject;
using EFProject.Data;

namespace EFProject
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var context = new ApplicationDbContext())
            {
                context.Database.EnsureCreated();
            }

            Application.Run(new MainForm());
        }
    }
}
