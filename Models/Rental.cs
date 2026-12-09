namespace CarRental;
public class Rental {
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CarId { get; set; }
    public DateTime Start { get; set; }
    public int Days { get; set; }
    public int Price { get; set; }
    public bool Closed { get; set; }
}
