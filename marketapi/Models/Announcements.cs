using System.ComponentModel.DataAnnotations;
namespace marketapi.Models
{
    public class Announcements
    {
        [Key]
        public int AnnouncementId { get; set; } 
        public string AnnouncementHeader { get; set; }
        public string AnnouncementContent { get; set; }
        public DateTime AnnouncementDate { get; set; }

    }
}
