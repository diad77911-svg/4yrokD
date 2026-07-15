using System;

namespace VectorTask
{

    public struct VectorTask
    {
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public VectorTask(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }


        public static VectorTask operator *(VectorTask v, double scalar)
        {
            return new VectorTask(v.X * scalar, v.Y * scalar, v.Z * scalar);
        }

        public static VectorTask operator *(double scalar, VectorTask v)
        {
            return v * scalar;
        }

        public static VectorTask operator +(VectorTask a, VectorTask b)
        {
            return new VectorTask(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static VectorTask operator -(VectorTask a, VectorTask b)
        {
            return new VectorTask(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public override string ToString()
        {
            return $"({X:F2}, {Y:F2}, {Z:F2})";
        }
    }
}