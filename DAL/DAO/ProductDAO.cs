using Casestudy.DAL.DomainClasses;
using Microsoft.EntityFrameworkCore;
namespace Casestudy.DAL.DAO
{
    public class ProductDAO
    {
        private readonly AppDbContext _db;

        public ProductDAO(AppDbContext db) {
            _db = db;
        }

        public async Task<List<Product>> getAllProductByBrandId(int id) {
            return await _db.Product!.Where(product => product.Brand!.Id == id).ToListAsync();
        }
    }
}
