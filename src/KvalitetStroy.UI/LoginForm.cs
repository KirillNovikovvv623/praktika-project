using KvalitetStroy.Core;
using KvalitetStroy.Data;

namespace KvalitetStroy.UI;

public class LoginForm : Form
{
    private readonly ObjectRepository _repository;
    private readonly TextBox _txtLogin;
    private readonly TextBox _txtPassword;
    private readonly Label _lblError;

    public UserAccount? AuthenticatedUser { get; private set; }

    public LoginForm(ObjectRepository repository)
    {
        _repository = repository;

        Text = "Авторизация — АИС ООО «Квалитет-Строй» v.1.2.0";
        Size = new Size(440, 310);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 9.5f);

        var lblHeader = new Label
        {
            Text = "АИС учета строительной документации\nООО «Квалитет-Строй»",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Location = new Point(25, 18),
            Size = new Size(380, 46)
        };

        var lblLogin = new Label { Text = "Логин сотрудника:", Location = new Point(25, 78), AutoSize = true };
        _txtLogin = new TextBox { Location = new Point(25, 100), Width = 370, Text = "admin" };

        var lblPass = new Label { Text = "Пароль:", Location = new Point(25, 134), AutoSize = true };
        _txtPassword = new TextBox { Location = new Point(25, 156), Width = 370, UseSystemPasswordChar = true, Text = "123" };

        var lblHint = new Label
        {
            Text = "Тестовые учетные записи: admin / 123, pto / 123, smeta / 123",
            ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 8.2f),
            Location = new Point(25, 186),
            AutoSize = true
        };

        _lblError = new Label
        {
            ForeColor = Color.Firebrick,
            Location = new Point(25, 206),
            Size = new Size(370, 20)
        };

        var btnLogin = new Button
        {
            Text = "Войти в систему",
            Location = new Point(25, 230),
            Size = new Size(180, 32),
            BackColor = Color.FromArgb(30, 90, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnLogin.Click += OnLoginClick;

        var btnCancel = new Button
        {
            Text = "Выход",
            Location = new Point(215, 230),
            Size = new Size(180, 32)
        };
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        AcceptButton = btnLogin;

        Controls.AddRange(new Control[]
        {
            lblHeader, lblLogin, _txtLogin, lblPass, _txtPassword, lblHint, _lblError, btnLogin, btnCancel
        });
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var user = _repository.Authenticate(_txtLogin.Text, _txtPassword.Text);
        if (user == null)
        {
            _lblError.Text = "Неверный логин или пароль. Проверьте учетные данные.";
            return;
        }

        AuthenticatedUser = user;
        DialogResult = DialogResult.OK;
        Close();
    }
}
