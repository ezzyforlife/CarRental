namespace CarRental;

public partial class RegisterForm : Form {
    private readonly AuthService auth = null!;
    public string RegisteredLogin { get; private set; } = "";

    public RegisterForm() { InitializeComponent(); }

    public RegisterForm(AuthService auth) : this() {
        this.auth = auth;
    }

    private void buttonRegister_Click(object? sender, EventArgs e) {
        if (textBoxPassword.Text != textBoxRepeat.Text) {
            MessageBox.Show("Пароли не совпадают.");
            return;
        }
        try {
            auth.Register(textBoxLogin.Text, textBoxPassword.Text);
            RegisteredLogin = textBoxLogin.Text.Trim();
            MessageBox.Show("Регистрация выполнена.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
}
