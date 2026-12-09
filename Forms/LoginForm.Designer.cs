namespace CarRental;

partial class LoginForm
{
    private Label labelLogin = null!;
    private TextBox textBoxLogin = null!;
    private Label labelPassword = null!;
    private TextBox textBoxPassword = null!;
    private Button buttonLogin = null!;
    private Button buttonRegister = null!;

    private void InitializeComponent()
    {
        labelLogin = new Label();
        textBoxLogin = new TextBox();
        labelPassword = new Label();
        textBoxPassword = new TextBox();
        buttonLogin = new Button();
        buttonRegister = new Button();
        SuspendLayout();

        labelLogin.Name = "labelLogin";
        labelLogin.Location = new Point(25, 20);
        labelLogin.Size = new Size(320, 26);
        labelLogin.Text = "Логин";
        Controls.Add(labelLogin);

        textBoxLogin.Name = "textBoxLogin";
        textBoxLogin.Location = new Point(25, 47);
        textBoxLogin.Size = new Size(340, 30);
        Controls.Add(textBoxLogin);

        labelPassword.Name = "labelPassword";
        labelPassword.Location = new Point(25, 92);
        labelPassword.Size = new Size(320, 26);
        labelPassword.Text = "Пароль";
        Controls.Add(labelPassword);

        textBoxPassword.Name = "textBoxPassword";
        textBoxPassword.Location = new Point(25, 119);
        textBoxPassword.Size = new Size(340, 30);
        textBoxPassword.UseSystemPasswordChar = true;
        Controls.Add(textBoxPassword);

        buttonLogin.Name = "buttonLogin";
        buttonLogin.Location = new Point(25, 177);
        buttonLogin.Size = new Size(150, 35);
        buttonLogin.Text = "Войти";
        buttonLogin.Click += buttonLogin_Click;
        Controls.Add(buttonLogin);

        buttonRegister.Name = "buttonRegister";
        buttonRegister.Location = new Point(185, 177);
        buttonRegister.Size = new Size(180, 35);
        buttonRegister.Text = "Регистрация";
        buttonRegister.Click += buttonRegister_Click;
        Controls.Add(buttonRegister);

        ClientSize = new Size(390, 240);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        Text = "Прокат автомобилей — вход";
        AcceptButton = buttonLogin;
        ResumeLayout(false);
        PerformLayout();
    }
}
