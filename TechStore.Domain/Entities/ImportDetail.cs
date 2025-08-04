using TechStore.Domain.Base;

namespace TechStore.Domain.Entities
{
    public class ImportDetail : BaseEntity
    {
        public Guid ProductId { get; set; }
        
        public virtual Product? Product { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal Amount => Quantity * Price;
    }
}