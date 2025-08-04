using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStore.Domain.Base;

namespace TechStore.Domain.Entities
{
    public class EmailTemplate : BaseAuditableEntity
    {
        public string Code { get; set; }
        
        public string Name { get; set; }

        public string Template { get; set; }
    }
}
