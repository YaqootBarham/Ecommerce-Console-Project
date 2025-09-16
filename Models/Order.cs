using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_console_Project.Models
{
    internal class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Customer Customer { get; set; }
        public DateTime creatAt { get; set; }
        public DateTime updateAt { get; set; }
        public List<Product> products { get; set; }
        public void getBill()
        {
            Console.WriteLine($"the Bill for costomer {Customer.Name}  : ");
            int i = 0;
            int sum = 0;
            foreach (var item in products)
            {
                Console.WriteLine($"{++i}.Product with name {item.Name} with Id {item.Id} with price{item.price} ");
            }
        }
    }
}
