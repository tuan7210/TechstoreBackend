using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStore.Domain.Base;

namespace TechStore.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public Guid CustommerId { get; set; }

        public virtual Customer? Customer { get; set; }

        public Guid ProductId { get; set; }

        public virtual Product? Product { get; set; }

        public int Quantity { get; set; }
    }
}
