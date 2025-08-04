using TechStore.Domain.Base;

namespace TechStore.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid CustomerId { get; set; }
        
        public virtual Customer? Customer { get; set; }

        public DateTimeOffset OrderDate { get; set; } = DateTime.UtcNow;

        public decimal TotalAmount { get; set; }

        public virtual ICollection<OrderDetail> Details { get; set; }
    }
}