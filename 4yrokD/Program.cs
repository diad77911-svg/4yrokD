using System;
using VectorTask;
using DecimalNumberTask;
using RGBColorTask;

namespace HomeworkModule4
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("1. Тривимірний вектор");
            VectorTask.VectorTask v1 = new VectorTask.VectorTask(1.5, 2.0, -3.0);
            VectorTask.VectorTask v2 = new VectorTask.VectorTask(0.5, -1.0, 4.0);

            Console.WriteLine($"v1 = {v1}");
            Console.WriteLine($"v2 = {v2}");
            Console.WriteLine($"v1 + v2 = {v1 + v2}");
            Console.WriteLine($"v1 - v2 = {v1 - v2}");
            Console.WriteLine($"v1 * 2 = {v1 * 2}");
            Console.WriteLine($"3 * v2 = {3 * v2}");




            Console.WriteLine("\n2. Десяткове число");
            DecimalNumber num = new DecimalNumber(255);
            Console.WriteLine($"Число: {num}");
            Console.WriteLine($"Двійкова: {num.ToBinary()}");
            Console.WriteLine($"Вісімкова: {num.ToOctal()}");
            Console.WriteLine($"Шістнадцяткова: {num.ToHexadecimal()}");

            DecimalNumber negative = new DecimalNumber(-42);
            Console.WriteLine($"\nЧисло: {negative}");
            Console.WriteLine($"Двійкова: {negative.ToBinary()}");
            Console.WriteLine($"Вісімкова: {negative.ToOctal()}");
            Console.WriteLine($"Шістнадцяткова: {negative.ToHexadecimal()}");

  


            Console.WriteLine("\n3. RGB колір");
            RGBColor color = new RGBColor(255, 128, 64);
            Console.WriteLine($"Колір: {color}");
            Console.WriteLine($"HEX: {color.ToHex()}");
            var hsl = color.ToHSL();
            Console.WriteLine($"HSL: H={hsl.H}°, S={hsl.S}%, L={hsl.L}%");
            var cmyk = color.ToCMYK();
            Console.WriteLine($"CMYK: C={cmyk.C}, M={cmyk.M}, Y={cmyk.Y}, K={cmyk.K}");




            RGBColor black = new RGBColor(0, 0, 0);
            var cmykBlack = black.ToCMYK();
            Console.WriteLine($"\nЧорний CMYK: C={cmykBlack.C}, M={cmykBlack.M}, Y={cmykBlack.Y}, K={cmykBlack.K}");
        }
    }
}