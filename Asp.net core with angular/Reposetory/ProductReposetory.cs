using Asp.net_core_with_angular.Controllers;
using Asp.net_core_with_angular.Data;
using Asp.net_core_with_angular.Model;
using Microsoft.EntityFrameworkCore;

namespace Asp.net_core_with_angular.Reposetory
{
    public class ProductReposetory
    {
        private readonly AppDbContext db;

        public ProductReposetory(AppDbContext dbContext)
        {
            this.db = dbContext;
        }

        public async Task<List<Product>>getAllProduct()
        {
            return await db.Products.ToListAsync();
        }

        public async Task SaveProduct(Product vm)
        {
            await db.Products.AddAsync(vm);
            await db.SaveChangesAsync();
        }

        internal async Task SaveProduct(ProductController vm)
        {
            throw new NotImplementedException();
        }
    }
}
