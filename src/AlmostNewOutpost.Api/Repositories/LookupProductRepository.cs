using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories
{
    public class LookupProductRepository:ILookupProductRepository
    {
        private readonly OutpostDbContext _db;
        public LookupProductRepository(OutpostDbContext db)
        {
            _db = db;
        }

        public async Task<LookupProductDto?> LookupByIdAsync(int productId)
        {
            LookupProductDto? products = await (
               from product in _db.Products
               join category in _db.Categories on product.CategoryId equals category.CategoryId
               where product.ProductId == productId
               select new LookupProductDto
               {
                   productId = product.ProductId,
                   name=product.Name,
                   categoryName=category.CategoryName,
                   priceCredits=product.PriceCredits,
               
               }).FirstOrDefaultAsync();
            return products;
        }

    }
}
