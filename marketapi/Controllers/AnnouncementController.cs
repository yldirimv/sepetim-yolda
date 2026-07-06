using marketapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace marketapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncementController : ControllerBase
    {
        private readonly AppDbContext dbcontext;

        public AnnouncementController(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        [Route("GetAnnouncements")]
        public async Task<IEnumerable<Announcements>> GetAnnouncements()
        {
            return await dbcontext.Announcements.ToListAsync();
        }

        [HttpGet]
        [Route("GetAnnouncementsById/{id}")]
        public async Task<Announcements> GetAnnouncementsById(int id)
        {
            return await dbcontext.FindAsync<Announcements>(id);
        }
        [HttpPost]
        [Route("AddAnnouncements")]
        public async Task<Announcements> AddAnnouncements(Announcements announcements)
        {
            dbcontext.Add(announcements);
            await dbcontext.SaveChangesAsync();
            return announcements;
        }
        [HttpPut]
        [Route("UpdateAnnouncements/{id}")]
        public async Task<Announcements> UpdateAnnouncements(Announcements announcements)
        {
            dbcontext.Update(announcements);
            await dbcontext.SaveChangesAsync();
            return announcements;
        }

        [HttpDelete]
        [Route("DeleteAnnouncements/{id}")]
        public bool DeleteAnnouncements(int id)
        {
            var islem = false;
            var result = dbcontext.Announcements.Find(id);
            if (result != null)
            {
                islem = true;
                dbcontext.Remove(result);
                dbcontext.SaveChanges();

            }
            else
            {
                return islem;
            }
            return islem;
        }
    }
}
