using ConsoleApp2.Database;
using ConsoleApp2.Exceptions;
using ConsoleApp2.Models;
using ConsoleApp2.Services;

class Program
{


    static void Main(string[] args)
    {
        try
        {
            ShopDb shopDb = new ShopDb();
            CategoryService categoryService = new CategoryService(shopDb);
            Category category1 = new Category { Id = 1, Name = "Electronics", Description = "Electronic items" };
            Category category2 = new Category { Id = 1, Name = "Books", Description = "Various books" };
            //Category category3 = new Category();

            categoryService.AddCategory(category1);
            categoryService.AddCategory(category2);
            //categoryService.AddCategory(category3);
            //var category = categoryService.CategoryGetById(3);
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine(ex);
        }
        catch(IdCheckException ex)
        {
            Console.WriteLine(ex);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }

    }
}