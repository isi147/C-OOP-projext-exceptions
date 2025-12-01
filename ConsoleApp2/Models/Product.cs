namespace ConsoleApp2.Models;

public class Product : BaseModel
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; }
}
