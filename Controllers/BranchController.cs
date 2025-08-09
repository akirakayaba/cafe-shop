using Casestudy.DAL;
using Casestudy.DAL.DAO;
using CaseStudyAPI.DAL.DomainClasses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Casestudy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BranchController : ControllerBase
    {
        readonly AppDbContext _ctx;

        public BranchController(AppDbContext context)
        {
            _ctx = context;
        }
        [HttpGet("{lat}/{lon}/{sn}")]
        public async Task<ActionResult<List<Branch>?>> Index(float lat, float lon, int sn)
        {
            BranchDAO dao = new (_ctx);
            return await dao.GetClosestStores(lat, lon, sn);
        }
    }
}
