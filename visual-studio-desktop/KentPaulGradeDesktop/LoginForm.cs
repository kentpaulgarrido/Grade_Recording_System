using System.Data;

namespace KentPaulGradeDesktop;

public sealed class LoginForm : Form
{
    private readonly TextBox _username = new();
    private readonly TextBox _password = new();
    private readonly Label _message = new();

    public LoginForm()
    {
        Text = "Login - " + AppConfig.AppName;
        Width = 920;
        Height = 580;
        StartPosition = FormStartPosition.CenterScreen;

        Paint += (_, e) =>
        {
            using var brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(15, 23, 42),
                Color.FromArgb(37, 99, 235),
                45f
            );

            e.Graphics.FillRectangle(brush, ClientRectangle);
        };

        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(15, 23, 42);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(34),
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        Controls.Add(layout);

        var hero = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            BackColor = Color.FromArgb(30, 41, 59)
        };

       

        var heroTitle = new Label
        {
            Text = "Kent Paul\nGarrido",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 34F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 110)
        };

        var heroSub = new Label
        {
            Text = "Shared MySQL database for web and desktop.",
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 12F),
            AutoSize = false,
            Width = 320,
            Height = 80,
            Location = new Point(28, 250)
        };

        hero.Controls.AddRange(new Control[] {  heroTitle, heroSub });
        layout.Controls.Add(hero, 0, 0);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(42),
            BackColor = Color.White
        };

        layout.Controls.Add(card, 1, 0);

        var title = new Label
        {
            Text = "Welcome back",
            Font = new Font("Segoe UI", 25F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Location = new Point(42, 60)
        };

       
        _username.PlaceholderText = "Username";
        _username.Text = "admin";
        _username.Location = new Point(46, 172);
        _username.Width = 320;
        _username.Height = 42;

        _password.PlaceholderText = "Password";
        _password.PasswordChar = '●';
        _password.Text = "";
        _password.Location = new Point(46, 232);
        _password.Width = 320;
        _password.Height = 42;

        var login = Ui.PrimaryButton("Login Securely");
        login.Location = new Point(46, 302);
        login.Width = 320;
        login.Click += (_, _) => Login();

        AcceptButton = login;

        _message.ForeColor = Color.FromArgb(220, 38, 38);
        _message.BackColor = Color.FromArgb(248, 250, 252);
        _message.AutoSize = false;
        _message.Location = new Point(46, 360);
        _message.Width = 320;
        _message.Height = 90;
        _message.TextAlign = ContentAlignment.TopLeft;

        card.Controls.AddRange(new Control[]
        {
            title,
         
            _username,
            _password,
            login,
            _message
        });
    }

    private void Login()
    {
        _message.Text = "";

        string username = _username.Text.Trim();
        string password = _password.Text;

        if (username == "")
        {
            _message.Text = "Please enter your username.";
            _username.Focus();
            return;
        }

        if (password == "")
        {
            _message.Text = "Please enter your password.";
            _password.Focus();
            return;
        }

        try
        {
            DataTable table = Database.Table(
                "SELECT id, name, username, password_hash, role FROM users WHERE username = @username LIMIT 1",
                Database.P("@username", username)
            );

            if (table.Rows.Count == 0)
            {
                _message.Text = "Invalid username or password.";
                return;
            }

            DataRow user = table.Rows[0];

            string name = Convert.ToString(user["name"]) ?? "User";
            string role = Convert.ToString(user["role"]) ?? "User";
            string storedHash = Convert.ToString(user["password_hash"]) ?? "";

            bool isPasswordCorrect = false;

            try
            {
                string normalizedHash = storedHash.Replace("$2y$", "$2a$");
                isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, normalizedHash);
            }
            catch
            {
                isPasswordCorrect = false;
            }

            if (!isPasswordCorrect)
            {
                _message.Text = "Invalid username or password.";
                return;
            }

            var main = new MainForm(name, role);
            main.FormClosed += (_, _) => Close();

            Hide();
            main.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Login failed.\n\n" + ex.Message,
                "Database/Login Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            _message.Text = "Login failed. Check MySQL/XAMPP and AppConfig.cs.";
        }
    }
}