using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_12_8.Example02
{
    internal class RegularUser : User
    {
        public RegularUser(string name)
        {
            Name = name;
        }
        public override Discount GetDiscount()
        {
            return new SpecificDiscounts(5); 
        }
    }
}
