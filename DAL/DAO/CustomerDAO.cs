using Casestudy.DAL.DomainClasses;
using Microsoft.EntityFrameworkCore;
namespace Casestudy.DAL.DAO
{
    public class CustomerDAO
    {
        private readonly AppDbContext _db;

        public CustomerDAO(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Customer> Register(Customer user)
        {
            await _db.Customer!.AddAsync(user);
            await _db.SaveChangesAsync();
            return user;
        }
        public async Task<Customer?> GetByEmail(string? email)
        {
            Customer? user = await _db.Customer!.FirstOrDefaultAsync(u => u.Email == email);
            return user;
        }
    }
}
