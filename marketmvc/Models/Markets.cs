using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
namespace marketmvc.Models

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