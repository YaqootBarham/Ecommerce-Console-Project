using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_console_Project.Models
{
    internal class Customer : User
    {
        public static int idcount = 0;
        public Customer()
        {
            creatAt = DateTime.Now;
            idcount *= 3352;
            idcount %= 1800;
            Id = idcount;
            orders = new List<Order>();
        }
        public string VisaInfo { get; set; }
        DateTime creatAt { get; set; }
        List<Order> orders { get; set; }

        public override Role access()
        {
            return Role.Costomer;
        }
    }
}
