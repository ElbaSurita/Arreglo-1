using System;

namespace ejercicio_arrays_DDR_1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Alan Daniel Garcia Mendez - 2025-1403
            int[] array = {10,20,30,40,50,60,70,80,90,100,
                           110,120,130,140,150,160,170,180,190,200}; 

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }

            Console.ReadLine();
        }
    }
}
