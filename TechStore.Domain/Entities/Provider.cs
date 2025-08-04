using TechStore.Domain.Base;
using static TechStore.Shared.Constants.Enums;

namespace TechStore.Domain.Entities
{
    public class Provider : BaseAuditableEntity
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string Email { get; set; }

        public string PhoneNo { get; set; }

        public ProviderStatus Status { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}