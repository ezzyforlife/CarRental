namespace CarRental;

public class AuthService {
    private readonly FileManager files;
    private List<User> users;

    public AuthService(FileManager files) {
        this.files = files;
        users = files.LoadUsers();
    }

    public User? Login(string login, string password) {
        foreach (User user in users)
            if (user.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase)
                && user.Password == password) return user;
        return null;
    }

    public void Register(string login, string password) {
        login = login.Trim();
        if (login.Length < 3 || login.Length > 30 ||
            login.Contains(';') || login.Contains('\r') || login.Contains('\n'))
            throw new ArgumentException("Введите логин 3–30 символов без ;");
        if (password.Length < 6 || password.Contains(';') ||
            password.Contains('\r') || password.Contains('\n'))
            throw new ArgumentException("Пароль: от 6 символов, без ; и переноса строки.");

        int nextId = 1;
        foreach (User user in users) {
            if (user.Login.Equals(login, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Логин уже занят.");
            if (user.Id >= nextId) nextId = user.Id + 1;
        }

        List<User> updated = new List<User>(users);
        updated.Add(new User { Id = nextId, Login = login, Password = password });
        files.SaveUsers(updated);
        users = updated;
    }
}
