namespace ConsoleApp2.Models;

public class Order : BaseModel
{
    public List<Product> Products { get; set; }
    public decimal TotalAmount { get; set; }

}
