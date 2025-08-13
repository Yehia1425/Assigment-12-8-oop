using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_12_8.Example02
{
    internal class FlatDiscount : Discount
    {
        public decimal FlatAmount { get; set; }
        public FlatDiscount(decimal amount)
        {
            Name = $"Flat Discount ${amount}";
            FlatAmount = amount;
        }
        public override double CalculateDiscount(decimal price, int quantity)
        {
            return (double)(FlatAmount * Math.Min(quantity, 1));
        }

    }
}
