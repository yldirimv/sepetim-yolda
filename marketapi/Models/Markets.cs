using System.ComponentModel.DataAnnotations;
namespace marketapi.Models

{
    
    public class Markets
    {
        [Key]
        public int MarketId { get; set; }   
        public string MarketName { get; set; }
        public string MarketAddress { get; set; }
        public string MarketPhone { get; set; }
    }
}
