using System.ComponentModel.DataAnnotations.Schema;

namespace EFCorePizzeria.Models;

public class Product
{
    // by using the word Id in the property it makes it a PK
    //[Key] by using this on top you can rename the property however u want
    public int Id { get; set; }
    public required string Name { get; set; }

    [Column(TypeName = "decimal(6, 2)")]
    public decimal Price { get; set; }
}
