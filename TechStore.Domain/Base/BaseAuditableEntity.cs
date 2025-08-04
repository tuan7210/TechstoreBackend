using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechStore.Domain.Base
{
    public class BaseAuditableEntity : BaseEntity
    {
        public DateTimeOffset CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid CreatedBy { get; set; }

        public DateTimeOffset UpdatedAt { get; set; } = DateTime.UtcNow;

        public Guid UpdatedBy { get; set; }
    }
}
