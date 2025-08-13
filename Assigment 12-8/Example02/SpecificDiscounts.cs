using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_12_8.Example02
{
    internal class SpecificDiscounts : Discount
    {
        public decimal Percentage { get; set; }
        public SpecificDiscounts(decimal percentage)
        {
            Name = $"{percentage}% Discount";
            Percentage = percentage;
        }
        public override double CalculateDiscount(decimal price, int quantity)
        {
            return (double)(price * quantity * (Percentage / 100));
        }
    }
}
