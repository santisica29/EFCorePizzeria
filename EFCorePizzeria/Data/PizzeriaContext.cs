using EFCorePizzeria.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCorePizzeria.Data;

public class PizzeriaContext : DbContext
{
    public DbSet<Customer> Customers { get; set; } = null;
    public DbSet<Order> Orders { get; set; } = null;
    public DbSet<Product> Products { get; set; } = null;
    public DbSet<OrderDetail> OrderDetails { get; set; } = null;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Data Source=(LocalDb)\MSSQLLocalDB; Initial Catalog=ContosoPizza; Integrated Security=True;");
    }
}
