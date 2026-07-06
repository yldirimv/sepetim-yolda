using System.ComponentModel.DataAnnotations;
namespace marketmvc.Models
{
    public class Orders
    {
        [Key]
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderAddress { get; set; }
        public int CustomerId { get; set; }

        
        public Customers Customer { get; set; }
        public ICollection<OrderItems> OrderItems { get; set; }
    }
}
