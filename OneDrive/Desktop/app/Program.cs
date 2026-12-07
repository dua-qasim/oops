namespace PerfumeSystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Db.Setup();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not connect to the database.\n\n" + ex.Message, "Database Error");
            return;
        }

        Application.Run(new LoginForm());
    }
}
