using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBillingSystem2
{
    internal class CustomerList
    {
        public static List<Customer> customers = new List<Customer>();
        public static int oid = 1;
        public static void AddCustomers(Customer customer)
        {
            customers.Add(customer);
            customer.No = oid++;

        }
        public static List<Customer> GetCustomers()
        {
            return customers;
        }
    }
}
