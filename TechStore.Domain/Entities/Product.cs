using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStore.Domain.Base;
using static TechStore.Shared.Constants.Enums;

namespace TechStore.Domain.Entities
{
    public class Product : BaseAuditableEntity
    {
        public string Name { get; set; }

        public Guid ProviderId { get; set; }

        public virtual Provider? Provider { get; set; }

        public string Description { get; set; }

        public string BarCode { get; set; }

        public ProductStatus Status { get; set; }

        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        
        public virtual ICollection<ProductPrice> ProductPrices { get; set; } = new List<ProductPrice>();
    }
}
