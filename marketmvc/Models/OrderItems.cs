using System.ComponentModel.DataAnnotations;
namespace marketmvc.Models
{
    public class OrderItems
    {
        [Key]
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }

        
        public Orders Order { get; set; }
        public Products Product { get; set; }
    }
}
