using marketapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace marketapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketController : ControllerBase
    {
        private readonly AppDbContext dbcontext;

        public MarketController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        [Route("GetMarkets")]
        public async Task<IEnumerable<Markets>> GetMarkets()
        {
            return await dbcontext.Markets.ToListAsync();
        }

        [HttpGet]
        [Route("GetMarketsById/{id}")]
        public async Task<Markets> GetMarketsById(int id)
        {
            return await dbcontext.FindAsync<Markets>(id);
        }
        [HttpPost]
        [Route("AddMarkets")]
        public async Task<Markets> AddMarkets(Markets markets)
        {
            dbcontext.Add(markets);
            await dbcontext.SaveChangesAsync();
            return markets;
        }
        [HttpPut]
        [Route("UpdateMarkets/{id}")]
        public async Task<Markets> UpdateMarkets(Markets markets)
        {
            dbcontext.Update(markets);
            await dbcontext.SaveChangesAsync();
            return markets;
        }
    }
}
