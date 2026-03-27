using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Box box = new Box();
            box.width = 2;
            box.height = 3;
            box.length = 5;

            box.Show();

            Console.WriteLine();

            float v = box.Volume(box.width, box.height, box.length);
            Console.WriteLine("объем: " + v);   
        }

        class Box
        {
            public float width;
            public float height;
            public float length;


            public void Show()
            {
                Console.WriteLine($"длина:" + width);
                Console.WriteLine($"высота:" + height);
                Console.WriteLine($"ширина:" + length);
            }

            public float Volume(float w, float h, float l)
            {
                return w * h * l;
            }
        }
    }
}

