using System.Globalization;

namespace CarRental;

public class FileManager {
    private readonly string folder;

    public FileManager(string folder) {
        this.folder = folder;
        Directory.CreateDirectory(folder);
        CreateFile("users.txt");
        CreateFile("rentals.txt");
        string path = GetPath("cars.txt");
        if (!File.Exists(path)) {
            string source = Path.Combine(AppContext.BaseDirectory,
                "Data", "cars.txt");
            File.Copy(source, path);
        }
    }
    private string GetPath(string name) => Path.Combine(folder, name);

    private void CreateFile(string name) {
        string path = GetPath(name);
        if (!File.Exists(path))
            File.WriteAllText(path, "");
    }
    private string[] ReadFields(string line, int count) {
        string[] fields = line.Split(';');
        if (fields.Length != count)
            throw new InvalidDataException("Неверный формат записи.");
        return fields;
    }

    public List<Car> LoadCars() {
        List<Car> cars = new List<Car>();
        foreach (string line in File.ReadAllLines(GetPath("cars.txt"))) {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] fields = ReadFields(line, 4);
            cars.Add(new Car { Id = int.Parse(fields[0]), Name = fields[1],
                Number = fields[2], Price = int.Parse(fields[3]) });
        }
        return cars;
    }

    public List<User> LoadUsers() {
        List<User> users = new List<User>();
        foreach (string line in File.ReadAllLines(GetPath("users.txt"))) {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] fields = ReadFields(line, 3);
            users.Add(new User { Id = int.Parse(fields[0]),
                Login = fields[1], Password = fields[2] });
        }
        return users;
    }

    public List<Rental> LoadRentals() {
        List<Rental> rentals = new List<Rental>();
        foreach (string line in File.ReadAllLines(GetPath("rentals.txt"))) {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] fields = ReadFields(line, 7);
            rentals.Add(new Rental {
                Id = int.Parse(fields[0]), UserId = int.Parse(fields[1]),
                CarId = int.Parse(fields[2]), Days = int.Parse(fields[4]),
                Start = DateTime.ParseExact(fields[3], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                Price = int.Parse(fields[5]), Closed = bool.Parse(fields[6])
            });
        }
        return rentals;
    }

    public void SaveUsers(List<User> users) {
        List<string> lines = new List<string>();
        foreach (User user in users)
            lines.Add(user.Id + ";" + user.Login + ";" + user.Password);
        SaveLines("users.txt", lines);
    }

    public void SaveRentals(List<Rental> rentals) {
        List<string> lines = new List<string>();
        foreach (Rental rental in rentals) {
            string date = rental.Start.ToString("yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);
            lines.Add(rental.Id + ";" + rental.UserId + ";" +
                rental.CarId + ";" + date + ";" + rental.Days + ";" +
                rental.Price + ";" + rental.Closed);
        }
        SaveLines("rentals.txt", lines);
    }

    private void SaveLines(string name, List<string> lines) {
        string path = GetPath(name);
        File.WriteAllLines(path + ".tmp", lines);
        File.Move(path + ".tmp", path, true);
    }
}
