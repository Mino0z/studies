using System;

namespace testowy_algorytm{
    class Program
    {
        static void Main(string[] args)
        {
           // 1 3 2 4 1 2 5 1 3
           
            int[] a = Array.ConvertAll<string, int>(Console.ReadLine().Split(" "), int.Parse);
            
            for(int i = 0; i < a.Length - 1; i++){
                for(int j = 0; j < a.Length - i -1; j++){
                    if(a[j] > a[j+1]){
                        int temp = a[j];
                        a[j] = a[j+1];
                        a[j+1] = temp;
                    }
                }
            }
            for (int num = 0; num < a.Length; num++){
                Console.Write(a[num]);
                if(!(num==a.Length-1)){
                Console.Write(", ");
                }
            }
        }
    }
}
