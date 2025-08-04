using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechStore.Shared.Constants
{
    public class Enums
    {
        public enum ProductStatus
        {
            Available = 1,
            OutOfStock = 2,
            Discontinued = 3
        }

        public enum ProviderStatus
        {
            Active = 1,
            Inactive = 2,
            Suspended = 3
        }

        public enum UserRole
        {
            Admin = 1,
            User = 2,
            Guest = 3
        }

        public enum UserType
        {
            Employee = 1,
            Customer = 2,
        }

        public enum OrderStatus
        {
            Ordered = 1,
            Confirmed = 2,
            Prepared = 3,
            Delivered = 4,
            Cancelled = 5
        }

        public enum ImportStatus
        {
            Draft = 1,
            Submitted = 2,
            Approved = 3,
            Delivering = 4,
            Importing = 5,
            Rejected = 6,
            Completed = 7,
            Cancelled = 8
        }
    }
}
