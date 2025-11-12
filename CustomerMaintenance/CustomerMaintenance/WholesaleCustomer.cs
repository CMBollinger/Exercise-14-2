using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMaintenance
{
    public class WholesaleCustomer : Customer
    {

        public string Company { get; set; } = "";

        public WholesaleCustomer()
            : base()
        {
            FirstName = "New";
            LastName = "Customer";
            Email = "";
            Company = "";
        }

        public WholesaleCustomer(string firstName, string lastName, string email, string company)
            : base(firstName, lastName, email)
        {
            Company = company;
        }

        public override string GetDisplayText() =>
            $"{FirstName} {LastName}, {Email}, {(Company)}";
    }
}
