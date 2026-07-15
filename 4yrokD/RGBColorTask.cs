using System;
using System.Globalization;

namespace RGBColorTask
{

    public struct RGBColor
    {
        public byte R { get; }
        public byte G { get; }
        public byte B { get; }

        public RGBColor(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }

        public string ToHex()
        {
            return $"#{R:X2}{G:X2}{B:X2}";
        }

        public (double H, double S, double L) ToHSL()
        {
            double r = R / 255.0;
            double g = G / 255.0;
            double b = B / 255.0;

            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double delta = max - min;

            double h = 0;
            double s = 0;
            double l = (max + min) / 2.0;

            if (delta != 0)
            {
                s = delta / (1 - Math.Abs(2 * l - 1));

                if (max == r)
                    h = (g - b) / delta + (g < b ? 6 : 0);
                else if (max == g)
                    h = (b - r) / delta + 2;
                else if (max == b)
                    h = (r - g) / delta + 4;

                h *= 60; 
            }

            if (h < 0) h += 360;

            return (Math.Round(h, 2), Math.Round(s * 100, 2), Math.Round(l * 100, 2));
        }

        public (double C, double M, double Y, double K) ToCMYK()
        {
            double r = R / 255.0;
            double g = G / 255.0;
            double b = B / 255.0;

            double k = 1 - Math.Max(r, Math.Max(g, b));
            if (k == 1) 
                return (0, 0, 0, 1);

            double c = (1 - r - k) / (1 - k);
            double m = (1 - g - k) / (1 - k);
            double y = (1 - b - k) / (1 - k);

            return (Math.Round(c, 4), Math.Round(m, 4), Math.Round(y, 4), Math.Round(k, 4));
        }

        public override string ToString()
        {
            return $"RGB({R}, {G}, {B})";
        }
    }
}