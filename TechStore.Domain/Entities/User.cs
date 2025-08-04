using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStore.Domain.Base;
using static TechStore.Shared.Constants.Enums;

namespace TechStore.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Account { get; set; }

        public string Password { get; set; }

        public UserType UserType { get; set; } = UserType.Customer;

        public UserRole UserRole { get; set; } = UserRole.Guest;
    }
}
