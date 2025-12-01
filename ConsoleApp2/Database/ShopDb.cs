using ConsoleApp2.Models;

namespace ConsoleApp2.Database;

public class ShopDb
{
    public List<Product> products = new List<Product>();
    public List<Category> categories = new List<Category>();
    public List<Order> orders = new List<Order>();
}
