using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class OrderAttribute : Attribute
    {
        public OrderAttribute(int order) 
        {
            Order = order;
        }
        public int Order { get; set; } = 0;
    }
}
