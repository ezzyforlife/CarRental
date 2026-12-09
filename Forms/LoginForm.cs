namespace CarRental;

public partial class LoginForm : Form {
    private readonly AuthService auth = null!;
    public User? CurrentUser { get; private set; }

    public LoginForm() { InitializeComponent(); }

    public LoginForm(AuthService auth) : this() {
        this.auth = auth;
    }

    private void buttonLogin_Click(object? sender, EventArgs e) {
        try {
            CurrentUser = auth.Login(textBoxLogin.Text,
                textBoxPassword.Text);
            if (CurrentUser == null) {
                MessageBox.Show("Неверный логин или пароль.");
                return;
            }
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void buttonRegister_Click(object? sender, EventArgs e) {
        using RegisterForm form = new RegisterForm(auth);
        if (form.ShowDialog() == DialogResult.OK) {
            textBoxLogin.Text = form.RegisteredLogin;
            textBoxPassword.Clear();
            textBoxPassword.Focus();
        }
    }
}
