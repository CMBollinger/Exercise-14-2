using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMaintenance
{
    public class RetailCustomer : Customer
    {

        public string HomePhone { get; set; } = "";

        public RetailCustomer()
            : base()
        {
            FirstName = "New";
            LastName = "Customer";
            Email = "";
            HomePhone = "";
        }
        public RetailCustomer(string firstName, string lastName, string email, string homePhone)
            : base(firstName, lastName, email)
        {

            HomePhone = homePhone;
        }
        
        public override string GetDisplayText() =>
            $"{FirstName} {LastName}, {Email}, ph: {HomePhone}";
    }
}
