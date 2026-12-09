namespace CarRental;

public partial class MainForm : Form {
    private readonly RentalService rentals = null!;
    private readonly User user = null!;
    public bool Logout { get; private set; }

    public MainForm() { InitializeComponent(); }

    public MainForm(RentalService rentals, User user) : this() {
        this.rentals = rentals;
        this.user = user;
        Text = "Прокат автомобилей — " + user.Login;
        RefreshLists();
    }

    private void RefreshLists() {
        gridCars.Rows.Clear();
        foreach (Car car in rentals.Cars) {
            string status = "Занят";
            if (rentals.IsCarAvailable(car.Id)) status = "Свободен";
            gridCars.Rows.Add(car.Id, car.Name, car.Number,
                car.Price, status);
        }
        gridHistory.Rows.Clear();
        foreach (Rental rental in rentals.GetHistory(user.Id)) {
            Car? car = rentals.FindCar(rental.CarId);
            string name = car == null ? "Автомобиль удалён" : car.Name;
            string status = rental.Closed ? "Завершён" : "Активен";
            gridHistory.Rows.Add(rental.Id, name,
                rental.Start.ToString("dd.MM.yyyy HH:mm"),
                rental.Days, rental.Price, status);
        }
        UpdateTotal();
    }

    private void UpdateTotal() {
        if (rentals == null) return;
        labelTotal.Text = "Выберите автомобиль";
        if (gridCars.CurrentRow == null) return;
        if (gridCars.CurrentRow.Cells[0].Value is not int carId) return;
        Car? car = rentals.FindCar(carId);
        if (car != null) {
            int price = rentals.CalculatePrice(car.Price,
                (int)numericDays.Value);
            labelTotal.Text = "Итого: " + price + " руб.";
        }
    }

    private void PriceChanged(object? sender, EventArgs e) => UpdateTotal();

    private void buttonRent_Click(object? sender, EventArgs e) => RunOperation(true);
    private void buttonReturn_Click(object? sender, EventArgs e) => RunOperation(false);

    private void RunOperation(bool rent) {
        DataGridView grid = rent ? gridCars : gridHistory;
        if (grid.CurrentRow == null) {
            MessageBox.Show(rent ? "Выберите автомобиль." : "Выберите прокат.");
            return;
        }
        try {
            int id = (int)grid.CurrentRow.Cells[0].Value;
            if (rent) rentals.Rent(user.Id, id, (int)numericDays.Value);
            else rentals.Return(user.Id, id);
            RefreshLists();
            MessageBox.Show(rent ? "Прокат оформлен." : "Автомобиль возвращён.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void buttonLogout_Click(object? sender, EventArgs e) {
        Logout = true;
        Close();
    }
}
