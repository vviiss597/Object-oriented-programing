using Backend.Api.Models;
namespace Backend.Api.Services;

public interface IProductService
{
    //Task <..> is an Async mission--> method run in background and not blocking the main thread
    
    //IEnumerable --> return a list of all products
    Task<IEnumerable<Product>> GetAllAsync();
    //GetByIdAsync --> search for a product by ID and return null if no item is found
    Task<Product?> GetByIdAsync(int id);
    //Add new product to the database
     Task<Product> AddAsync(Product product);
     //Delete a product by its ID and return true if successful, false if not found
    Task<bool> DeleteAsync(int id);
    //Update
    Task<Product?> UpdateAsync(int id, Product product);
    //Search for product by name  or category and return a list of matching products
    Task<IEnumerable<Product>> SearchAsync(string term);
}