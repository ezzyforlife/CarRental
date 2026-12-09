namespace CarRental;

static class Program {
    [STAThread]
    static void Main() {
        ApplicationConfiguration.Initialize();
        try {
            string folder = Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
                "CarRental", "TextDataSimple");
            FileManager files = new FileManager(folder);
            AuthService auth = new AuthService(files);
            RentalService rentals = new RentalService(files);

            while (true) {
                using LoginForm login = new LoginForm(auth);
                if (login.ShowDialog() != DialogResult.OK) break;
                using MainForm main = new MainForm(rentals,
                    login.CurrentUser!);
                main.ShowDialog();
                if (!main.Logout) break;
            }
        }
        catch (Exception ex) {
            MessageBox.Show(ex.Message, "Ошибка приложения");
        }
    }
}
