using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_12_8.Example02
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount()
        {
            Name = "Buy One Get One 50% Off";
        }
        public override double CalculateDiscount(decimal price, int quantity)
        {
            return (double)(price / 2) * (quantity / 2);
        }
    }
}
