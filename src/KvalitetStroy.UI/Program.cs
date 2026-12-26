using KvalitetStroy.Data;

namespace KvalitetStroy.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var repository = new ObjectRepository();
        var cache = new DictionaryCacheService();

        using var loginForm = new LoginForm(repository);
        if (loginForm.ShowDialog() == DialogResult.OK && loginForm.AuthenticatedUser != null)
        {
            Application.Run(new MainForm(loginForm.AuthenticatedUser, repository, cache));
        }
    }
}
