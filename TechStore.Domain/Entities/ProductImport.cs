using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStore.Domain.Base;
using static TechStore.Shared.Constants.Enums;

namespace TechStore.Domain.Entities
{
    public class ProductImport : BaseAuditableEntity
    {
        public Guid ProviderId { get; set; }

        public virtual Provider? Provider { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTimeOffset ImportDate { get; set; }

        public ImportStatus Status { get; set; } = ImportStatus.Draft;

        public virtual ICollection<ImportDetail> Details { get; set; } = new List<ImportDetail>();
    }
}
