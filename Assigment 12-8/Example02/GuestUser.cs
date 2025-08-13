using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_12_8.Example02
{
    internal class GuestUser : User
    {

        public GuestUser(string name)
        {
            Name = name;
        }
        public override Discount GetDiscount()
        {
            return null;
        }
    }
}
