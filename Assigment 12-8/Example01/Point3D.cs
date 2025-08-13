using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_12_8.Example01
{
    internal class Point3D : ICloneable, IComparable<Point3D>
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Point3D()
        {
            
        }
        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates : ({X}, {Y}, {Z})";
        }


        public object Clone()
        {

            return new Point3D()
            {
                X = this.X,
                Y = this.Y,
                Z = this.Z
            };
        }

        public int CompareTo(Point3D? other)
        {

            int c = X.CompareTo(other?.X);

            return c != 0 ? c : Y.CompareTo(other?.Y);


        }
    }
}
