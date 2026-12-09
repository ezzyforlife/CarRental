namespace CarRental;

partial class RegisterForm
{
    private Label labelLogin = null!;
    private TextBox textBoxLogin = null!;
    private Label labelPassword = null!;
    private TextBox textBoxPassword = null!;
    private Label labelRepeat = null!;
    private TextBox textBoxRepeat = null!;
    private Button buttonRegister = null!;
    private Button buttonCancel = null!;

    private void InitializeComponent()
    {
        labelLogin = new Label();
        textBoxLogin = new TextBox();
        labelPassword = new Label();
        textBoxPassword = new TextBox();
        labelRepeat = new Label();
        textBoxRepeat = new TextBox();
        buttonRegister = new Button();
        buttonCancel = new Button();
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

        labelRepeat.Name = "labelRepeat";
        labelRepeat.Location = new Point(25, 164);
        labelRepeat.Size = new Size(320, 26);
        labelRepeat.Text = "Повторите пароль";
        Controls.Add(labelRepeat);

        textBoxRepeat.Name = "textBoxRepeat";
        textBoxRepeat.Location = new Point(25, 191);
        textBoxRepeat.Size = new Size(340, 30);
        textBoxRepeat.UseSystemPasswordChar = true;
        Controls.Add(textBoxRepeat);

        buttonRegister.Name = "buttonRegister";
        buttonRegister.Location = new Point(25, 248);
        buttonRegister.Size = new Size(190, 35);
        buttonRegister.Text = "Создать аккаунт";
        buttonRegister.Click += buttonRegister_Click;
        Controls.Add(buttonRegister);

        buttonCancel.Name = "buttonCancel";
        buttonCancel.Location = new Point(225, 248);
        buttonCancel.Size = new Size(140, 35);
        buttonCancel.Text = "Отмена";
        buttonCancel.DialogResult = DialogResult.Cancel;
        Controls.Add(buttonCancel);

        ClientSize = new Size(390, 310);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        Text = "Регистрация";
        AcceptButton = buttonRegister;
        CancelButton = buttonCancel;
        ResumeLayout(false);
        PerformLayout();
    }
}
