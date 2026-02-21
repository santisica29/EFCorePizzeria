namespace EFCorePizzeria.Models;
public class Customer
{
    public int Id { get; set; }

    // this prevents a compiler warning, ef core see string without ? and makes it non null
    // this meaning adding a = null;
    // required is the correct modern approach
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public required ICollection<Order> Orders { get; set; }
}
