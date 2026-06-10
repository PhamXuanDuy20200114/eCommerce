using ProductAPI.Application.Interfaces;
using ProductAPI.Domain.Entities;
using ProductAPI.Infrastructure.Data;
using System.Linq.Expressions;
using eCommerce.SharedLibruary.Responses;
using eCommerce.SharedLibruary.Logs;
using Microsoft.EntityFrameworkCore;

namespace ProductAPI.Infrastructure.Repositories
{
    public class ProductRepository(ProductDbContext context) : IProduct
    {
        public async Task<Response> CreateAsync(Product entity)
        {
            try
            {
                // Check if the product already exist
                var getProduct = await GetByAsync(_ => _.Name!.Equals(entity.Name));
                if(getProduct is not null && !string.IsNullOrEmpty(getProduct.Name))
                {
                    return new Response(false, $"{entity.Name} is already added");
                }
                var currentEntity = context.Products.Add(entity).Entity;
                await context.SaveChangesAsync();
                if(currentEntity is not null && currentEntity.Id > 0)
                
                    return new Response(true, $"{entity.Name} is added to database successfully");
                else
                    return new Response(false, $"Error occured while adding {entity.Name}");
                
            }
            catch (Exception ex) { 
                // Log the original exception
                LogException.LogExceptions(ex);

                // Display scary-free message to the client
                return new Response(false, "Error occurred adding new Product");
            }
        }
        public async Task<Response> UpdateAsync(Product entity)
        {
            try
            {
                // Check if the product already exist
                var product = await FindByIdAsync(entity.Id);
                if (product is null)
                {
                    return new Response(false, $"{entity.Name} is not found");
                }
                context.Entry(product).State = EntityState.Detached;
                context.Products.Update(entity);
                await context.SaveChangesAsync();
                return new Response(true, $"{entity.Name} is updated successfully");
            }
            catch (Exception ex)
            {
                // Log the original exception
                LogException.LogExceptions(ex);

                // Display scary-free message to the client
                return new Response(false, "Error occurred updating Product");
            }
        }
        public async Task<Response> DeleteAsync(Product entity)
        {
            try
            {
                // Check if the product already exist
                var getProduct = await FindByIdAsync(entity.Id);
                if (getProduct is null)
                {
                    return new Response(false, $"Product is not found");
                }
                context.Products.Remove(getProduct);
                await context.SaveChangesAsync();
                return new Response(true, $"{getProduct.Name} is deleted successfully");
            }
            catch (Exception ex)
            {
                // Log the original exception
                LogException.LogExceptions(ex);

                // Display scary-free message to the client
                return new Response(false, "Error occurred deleting new Product");
            }
        }
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                var products = await context.Products.AsNoTracking().ToListAsync();
                return products is not null ? products : null!;
            }
            catch (Exception ex)
            {
                // Log the original exception
                LogException.LogExceptions(ex);

                // Display scary-free message to the client
                throw new Exception("Error occured retrieving product");
            }
        }
        public async Task<Product> FindByIdAsync(int id)
        {
            try
            {
                var product = await context.Products.FindAsync(id);
                return product is not null ? product : null!;
            }
            catch (Exception ex)
            {
                // Log the original exception
                LogException.LogExceptions(ex);
                throw new Exception("Error occured retrieving product");
            }
        }
        public async Task<Product> GetByAsync(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var product = await context.Products.Where(predicate).FirstOrDefaultAsync()!;
                return product is not null ? product : null!;
            }
            catch (Exception ex)
            {
                // Log the original exception
                LogException.LogExceptions(ex);
                throw new Exception("Error occured retrieving product");
            }
        }
    }
}
