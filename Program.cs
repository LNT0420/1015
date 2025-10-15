using System;

namespace _1015
{
    internal class Program
    {
        static void Main(string[] args) { 

            Console.WriteLine("Enter x");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter y");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter z");
            int c= int.Parse(Console.ReadLine());

            Console.WriteLine("The Answer");
            Console.WriteLine(FindClosest(a, b, c));

            //同傳值 int 1 or 2 or 0 輸入x y z
            int FindClosest(int x, int y, int z)
            {
                //1.輸入
                //先算x跟y到z的距離
                int dx = x - z;
                int dy = y - z;

                //2.處理
                if (dx < 0) dx = -dx;
                if (dy < 0) dy = -dy;

                //3.輸出
                if (dx < dy)
                {
                    return 1;
                }
                else if (dx > dy)
                {
                    return 2;
                }
                else
                {
                    return 0;
                }

            }

        }
    }
}
