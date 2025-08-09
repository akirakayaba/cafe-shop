using CaseStudyAPI.DAL.DomainClasses;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Casestudy.DAL.DAO
{
    public class BranchDAO
    {
        private readonly AppDbContext _db;
        public BranchDAO(AppDbContext _ctx) {
            _db = _ctx;
        }
        public async Task<List<Branch>?> GetClosestStores(float? lat, float? lon, int? sn)
        {
            List<Branch>? storeDetails = null;
            try
            {
                var latParam = new SqlParameter("@lat", lat);
                var lonParam = new SqlParameter("@lon", lon);
                var snParam = new SqlParameter("@sn", sn);
                var query = _db.Branches?.FromSqlRaw("dbo.pGetClosestStores @lat, @lon, @sn", latParam,
                lonParam, snParam);
                storeDetails = await query!.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return storeDetails;
        }
    }
}
