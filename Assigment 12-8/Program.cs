using Assigment_12_8.Example01;
using Assigment_12_8.Example02;

namespace Assigment_12_8
{
    internal class Program
    {
        #region Q1
        //static Point3D ReadPoint(string pointName)
        //{
        //    double x, y, z;

        //    Console.WriteLine($"Enter you X : {pointName}");
        //    while (!double.TryParse(Console.ReadLine(), out x))
        //    {
        //        Console.WriteLine("Invalid input. Please enter a valid number for X.");
        //    }

        //    Console.WriteLine($"Enter you Y : {pointName}");
        //    while (!double.TryParse(Console.ReadLine(), out y))
        //    {
        //        Console.WriteLine("Invalid input. Please enter a valid number for Y.");
        //    }

        //    Console.WriteLine($"Enter you Z : {pointName}");
        //    while (!double.TryParse(Console.ReadLine(), out z))
        //    {
        //        Console.WriteLine("Invalid input. Please enter a valid number for Z.");
        //    }


        //    return new Point3D(x, y, z);
        //} 
        #endregion

        static void Main(string[] args)
        {
            #region Q1

            //Point3D P = new Point3D(10,20,30);
            //Console.WriteLine(P);

            //Point3D P01=ReadPoint("P01");
            //Console.WriteLine(P01);
            //Point3D P02 = ReadPoint("P02");
            //Console.WriteLine(P02);

            //Point3D[] Arr01 = { new Point3D(10, 20, 30), new Point3D(30, 40, 50), new Point3D(50, 60, 70) };
            //Array.Sort(Arr01);
            //Console.WriteLine("\nSort Data");

            //foreach (var item in Arr01)
            //{
            //    Console.WriteLine(item);
            //}

            //Point3D point3D = (Point3D)P01.Clone();
            //Console.WriteLine("\nClone Data");

            #endregion

            #region Q2

            //Console.Write("Enter your name:" );
            //string userName = Console.ReadLine();


            //Console.Write("Enter user type (Regular, Premium, Guest): ");
            //string userType = Console.ReadLine();


            //User user;

            //switch(userType)
            //{
            //    case "regular":
            //        user = new RegularUser(userName);
            //        break;
            //    case "premium":
            //        user = new PremiumUser(userName);
            //        break;
            //    case "guest":
            //        user = new GuestUser(userName);
            //        break;
            //    default:
            //        Console.WriteLine("Invalid user type. Defaulting to Guest.");
            //        user = new GuestUser(userName);
            //        break;
            //}


            //decimal price;
            //int quantity;

            //Console.Write("Enter product price: ");
            //while (!decimal.TryParse(Console.ReadLine(), out price) || price < 0)
            //Console.Write("Invalid. Enter price again: ");

            //Console.Write("Enter quantity: ");
            //while (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
            //Console.Write("Invalid. Enter quantity again: ");

            //Discount discount = user.GetDiscount();
            //decimal discountAmount = (decimal)(discount?.CalculateDiscount(price, quantity) ?? 0);
            //decimal finalPrice = (price * quantity) - discountAmount;

            //Console.WriteLine($"\nUser: {user.Name} ({userType})");
            //Console.WriteLine($"Original Price: {price * quantity:C}");
            //Console.WriteLine($"Discount Applied: {(discount != null ? discount.Name : "No Discount")}");
            //Console.WriteLine($"Discount Amount: {discountAmount:C}");
            //Console.WriteLine($"Final Price: {finalPrice:C}");
            #endregion


        }
    }
}
