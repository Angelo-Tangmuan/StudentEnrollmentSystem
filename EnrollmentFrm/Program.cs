namespace EnrollmentFrm
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Log in first. "Log out" comes back here; closing the login window quits.
            bool showLogin = true;
            while (showLogin)
            {
                using Loginfrm login = new Loginfrm();
                if (login.ShowDialog() != DialogResult.OK || login.User == null)
                    break;

                using Main main = new Main(login.User);
                main.ShowDialog();
                showLogin = main.LoggedOut;
            }
        }
    }
}
