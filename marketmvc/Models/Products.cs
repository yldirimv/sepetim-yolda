using System.ComponentModel.DataAnnotations;
namespace marketmvc.Models
{
    
    public class Products
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int ProductStock { get; set; }
        public decimal Price { get; set; }
    }
}
