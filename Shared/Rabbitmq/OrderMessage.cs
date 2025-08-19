using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Rabbitmq
{
    public class OrderMessage
    {
        public Guid ProductId {  get; set; }
        public int Quantity { get; set; }
    }
}
