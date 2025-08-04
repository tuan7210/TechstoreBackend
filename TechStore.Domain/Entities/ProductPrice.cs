using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStore.Domain.Base;

namespace TechStore.Domain.Entities
{
    public class ProductPrice : BaseAuditableEntity
    {
        public Guid ProductId { get; set; }

        public virtual Product? Product { get; set; }

        public decimal Price { get; set; }
    }
}
