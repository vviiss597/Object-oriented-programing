using Backend.Api.Data; //Import AppDbContext form Data file
using Backend.Api.Models; // Import Product form Models file
using Microsoft.EntityFrameworkCore; // Import EntityFrameworkCore for database operations--> for ToListAsync()

namespace Backend.Api.Services; //declare the document is in Services file

public class ProductService : IProductService //Inherit from IProductService interface to implement the methods defined in the interface
{
    //set a private Readonly variable to interact with the database context
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
        //await --> asynchronous operation
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id).AsTask();
    }

    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product  = await _context.Products.FindAsync(id);
        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Product?> UpdateAsync(int id, Product product)
    {
        var existingProduct = await _context.Products.FindAsync(id);
        if (existingProduct is null)
        {
            return null;
        }

        //product --> the updated product
        //existingProduct --> the original product in the database
        existingProduct.ProductName = product.ProductName;
        existingProduct.Category = product.Category;
        existingProduct.UnitsInStock = product.UnitsInStock;
        existingProduct.UnitPrice = product.UnitPrice;
        existingProduct.Discontinued = product.Discontinued;

        await _context.SaveChangesAsync();
        return existingProduct;
    }

    public async Task<IEnumerable<Product>> SearchAsync(string term)
    {
        return await _context.Products
            .Where(p => p.ProductName.Contains(term))  //search the product by term
            .ToListAsync();  //return the result in list 
    }
}