using ConsoleApp2.Database;

namespace ConsoleApp2.Services;

public abstract class BaseService
{
    protected static ShopDb _shopDb;
    public BaseService(ShopDb shopDb)
    {
        _shopDb = shopDb;
    }
}
