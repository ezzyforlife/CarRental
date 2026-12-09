namespace CarRental;

public class RentalService {
    private readonly FileManager files;
    private readonly List<Car> cars;
    private List<Rental> rentals;

    public RentalService(FileManager files) {
        this.files = files;
        cars = files.LoadCars();
        rentals = files.LoadRentals();
    }
    public IReadOnlyList<Car> Cars => cars;

    public Car? FindCar(int carId) {
        foreach (Car car in cars)
            if (car.Id == carId) return car;
        return null;
    }

    public bool IsCarAvailable(int carId) {
        if (FindCar(carId) == null) return false;
        foreach (Rental rental in rentals)
            if (rental.CarId == carId && !rental.Closed) return false;
        return true;
    }

    public int CalculatePrice(int price, int days) {
        if (price <= 0 || days < 1 || days > 30)
            throw new ArgumentException("Неверный тариф или срок.");
        return checked(price * days);
    }

    public List<Rental> GetHistory(int userId) {
        List<Rental> history = new List<Rental>();
        foreach (Rental rental in rentals)
            if (rental.UserId == userId) history.Add(rental);
        return history;
    }

    public void Rent(int userId, int carId, int days) {
        Car? car = FindCar(carId);
        if (car == null)
            throw new ArgumentException("Автомобиль не найден.");
        if (!IsCarAvailable(carId))
            throw new InvalidOperationException("Автомобиль занят.");
        int price = CalculatePrice(car.Price, days);
        int nextId = 1;
        foreach (Rental item in rentals)
            if (item.Id >= nextId) nextId = item.Id + 1;
        Rental rental = new Rental {
            Id = nextId, UserId = userId, CarId = carId,
            Start = DateTime.Now, Days = days, Price = price, Closed = false
        };

        List<Rental> updated = new List<Rental>(rentals);
        updated.Add(rental);
        files.SaveRentals(updated);
        rentals = updated;
    }

    public void Return(int userId, int rentalId) {
        foreach (Rental rental in rentals) {
            if (rental.Id == rentalId && rental.UserId == userId &&
                !rental.Closed) {
                rental.Closed = true;
                try {
                    files.SaveRentals(rentals);
                }
                catch {
                    rental.Closed = false;
                    throw;
                }
                return;
            }
        }
        throw new InvalidOperationException("Нет активного проката.");
    }
}
