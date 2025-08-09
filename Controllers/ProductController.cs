using Casestudy.DAL;
using Casestudy.DAL.DAO;
using Casestudy.DAL.DomainClasses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Casestudy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        readonly AppDbContext _context;

        public ProductController(AppDbContext ctx)
        {
            _context = ctx;
        }

        [HttpGet]
        [Route("{brandid}")]
        public async Task<ActionResult<List<Product>>> getAllProductByBrandId(int brandid) {
            ProductDAO dao = new(_context!);
            List<Product> productsForBrand = await dao.getAllProductByBrandId(brandid);
            return productsForBrand;
        }
    }
}
